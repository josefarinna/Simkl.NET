using System.Net;

namespace SimklNET
{
    internal static partial class RequestHandler
    {
        private const string AuthorizationPath = "oauth2/authorize";
        private const string CodeChallengeMethod = "S256";

        internal static string CreateAuthorizationUrl(SimklContext context, string clientID, string redirectUri, string codeChallenge,
            SimklAccessScope? scope = null, string? state = null)
        {
            ValidateAuthorizationUrlArguments(clientID, redirectUri, codeChallenge, state);
            return BuildAuthorizationUrl(context, clientID, redirectUri, codeChallenge, scope, state);
        }

        internal static async Task<SimklResponse<SimklDevice>> GetDeviceAsync(SimklContext context, DeviceRequest request,
            CancellationToken cancellationToken = default)
        {
            SimklResponse<SimklDevice> response = await ExecuteSingleItemRequestAsync<SimklDevice>(context, request, cancellationToken).ConfigureAwait(false);
            context.Device = response.Content;

            return response;
        }

        internal static async Task<SimklResponse<SimklAuthorization>> GetAuthorizationAsync(SimklContext context,
            AuthorizationRequest request, CancellationToken cancellationToken = default)
        {
            SimklResponse<SimklAuthorization> response = await ExecuteSingleItemRequestAsync<SimklAuthorization>(context, request, cancellationToken).ConfigureAwait(false);
            context.Authorization = response.Content;

            // The PKCE code verifier is single-use, so it must not be reused for later exchanges.
            context.CodeVerifier = null;

            return response;
        }

        internal static async Task<SimklResponse<SimklAuthorization>> RefreshAuthorizationAsync(SimklContext context,
            AuthorizationRefreshRequest request, CancellationToken cancellationToken = default)
        {
            SimklResponse<SimklAuthorization> response = await ExecuteSingleItemRequestAsync<SimklAuthorization>(context, request, cancellationToken).ConfigureAwait(false);
            context.Authorization = response.Content;

            return response;
        }

        internal static async Task<SimklResponse> RevokeAuthorizationAsync(SimklContext context,
            AuthorizationRevokeRequest request, CancellationToken cancellationToken = default)
        {
            SimklResponse response = await ExecuteNoContentRequestAsync(context, request, cancellationToken).ConfigureAwait(false);

            if (context.Authorization is SimklAuthorization authorization
                && (request.SimklAuthorizationRevokePost.Token == authorization.AccessToken
                    || request.SimklAuthorizationRevokePost.Token == authorization.RefreshToken))
            {
                // Revoking either token of a grant invalidates the current authorization.
                context.Authorization = SimklAuthorization.CreateWith(string.Empty, string.Empty);
            }

            return response;
        }

        internal static async Task<SimklResponse<SimklAuthorization>> PollForAuthorizationAsync(SimklContext context,
            AuthorizationPollRequest request, SimklDevice device, CancellationToken cancellationToken = default)
        {
            request.Validate();

            uint intervalInSeconds = device.IntervalInSeconds;
            uint totalExpiredSeconds = 0;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var pollRequest = new AuthorizationPollRequest
                {
                    SimklAuthorizationPollPost = request.SimklAuthorizationPollPost,
                    Flags = request.Flags
                };

                using RequestResponse response = await ExecutePollingRequestAsync(context, pollRequest, cancellationToken).ConfigureAwait(false);

                if (response.ResponseMessage.StatusCode == HttpStatusCode.OK)
                {
                    var contentResponse = (ContentRequestResponse)response;
                    SimklAuthorization? authorization = await contentResponse.ResponseContentStream.ReadAsJsonAsync<SimklAuthorization>(cancellationToken).ConfigureAwait(false);
                    context.Authorization = authorization;

                    return SimklResponse<SimklAuthorization>.Create(
                        response.ResponseMessage.StatusCode, authorization, response.SimklHeaders,
                        response.ResponseMessage.Headers, response.ResponseMessage.Content.Headers);
                }

                if (response is PendingPollingResponse pendingResponse)
                {
                    // "slow_down": the device polled faster than the interval, so 5 seconds must be added to the interval.
                    if (pendingResponse.IsSlowDown)
                        intervalInSeconds += Constants.OAuthErrors.SlowDownIntervalIncreaseInSeconds;

                    totalExpiredSeconds += intervalInSeconds;

                    if (totalExpiredSeconds >= device.ExpiresInSeconds)
                    {
                        throw new SimklApiAuthenticationDeviceException("Device authorization polling timed out.", pendingResponse.Parameters);
                    }

                    await Task.Delay(TimeSpan.FromSeconds(intervalInSeconds), cancellationToken).ConfigureAwait(false);
                    continue;
                }

                // Unsuccessful status codes are already handled while executing the request,
                // so only unexpected successful status codes remain here.
                throw new SimklApiAuthenticationDeviceException("Device authorization polling failed - unexpected response status code",
                    await ExceptionParameters.CreateAsync(request, response.ResponseMessage, response.SimklHeaders, true, cancellationToken).ConfigureAwait(false));
            }
        }

        private static async Task<RequestResponse> ExecutePollingRequestAsync(SimklContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            PrepareRequest(context, request);

            HttpClient httpClient = context.GetHttpClient();

            HttpResponseMessage responseMessage = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken).ConfigureAwait(false);

            try
            {
                SimklResponseHeaders simklHeaders = ParseSimklResponseHeaders(responseMessage.Headers);

                if (!responseMessage.IsSuccessStatusCode)
                {
                    ExceptionParameters parameters = await ExceptionParameters.CreateAsync(request, responseMessage, simklHeaders,
                                                                                           true, cancellationToken).ConfigureAwait(false);

                    string? error = parameters.ErrorResponse?.Error;

                    // "authorization_pending" and "slow_down" are the normal shape of the polling loop, not failures.
                    if (responseMessage.StatusCode == HttpStatusCode.BadRequest
                        && (error == Constants.OAuthErrors.AuthorizationPending || error == Constants.OAuthErrors.SlowDown))
                    {
                        return new PendingPollingResponse
                        {
                            ResponseMessage = responseMessage,
                            SimklHeaders = simklHeaders,
                            Parameters = parameters,
                            IsSlowDown = error == Constants.OAuthErrors.SlowDown
                        };
                    }

                    throw CreateException(parameters);
                }

#if NET5_0_OR_GREATER
                Stream responseContentStream = await GetResponseContentStreamAsync(responseMessage, cancellationToken).ConfigureAwait(false);
#else
                Stream responseContentStream = await GetResponseContentStreamAsync(responseMessage).ConfigureAwait(false);
#endif

                return new ContentRequestResponse
                {
                    ResponseMessage = responseMessage,
                    ResponseContentStream = responseContentStream,
                    SimklHeaders = simklHeaders
                };
            }
            catch
            {
                responseMessage.Dispose();
                throw;
            }
        }

        private static string BuildAuthorizationUrl(SimklContext context, string clientID, string redirectUri, string codeChallenge,
            SimklAccessScope? scope, string? state)
        {
            var uriParams = new List<KeyValuePair<string, string>>
            {
                new("response_type", "code"),
                new("client_id", clientID),
                new("redirect_uri", redirectUri),
                new("code_challenge", codeChallenge),
                new("code_challenge_method", CodeChallengeMethod)
            };

            if (scope.HasValue && scope.Value != SimklAccessScope.Unspecified)
                uriParams.Add(new("scope", scope.Value.ToJson()!));

            if (!string.IsNullOrEmpty(state))
                uriParams.Add(new("state", state!));

            IEnumerable<string> encodedParams = uriParams.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}");
            return $"{context.BaseAuthorizationUri}{AuthorizationPath}?{string.Join("&", encodedParams)}";
        }

        private static void ValidateAuthorizationUrlArguments(string clientID, string redirectUri, string codeChallenge, string? state)
        {
            if (string.IsNullOrEmpty(clientID) || clientID.ContainsWhiteSpace())
                throw new ArgumentException("client id not valid", nameof(clientID));

            if (string.IsNullOrEmpty(redirectUri) || redirectUri.ContainsWhiteSpace())
                throw new ArgumentException("redirect uri not valid", nameof(redirectUri));

            if (string.IsNullOrEmpty(codeChallenge) || codeChallenge.ContainsWhiteSpace())
                throw new ArgumentException("code challenge not valid", nameof(codeChallenge));

            if (state != null && (state.Length == 0 || state.ContainsWhiteSpace()))
                throw new ArgumentException("state not valid", nameof(state));
        }
    }

    internal record class PendingPollingResponse : RequestResponse
    {
        internal required ExceptionParameters Parameters { get; init; }

        internal required bool IsSlowDown { get; init; }
    }
}
