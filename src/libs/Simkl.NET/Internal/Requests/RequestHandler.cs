using System.Net;
using System.Net.Http.Headers;

namespace SimklNET
{
    internal static partial class RequestHandler
    {
        internal static async Task<SimklResponse> ExecuteNoContentRequestAsync(SimklContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            using RequestResponse response = await ExecuteRequestAsync(false, context, request, cancellationToken).ConfigureAwait(false);
            return SimklResponse.Create(response.ResponseMessage.StatusCode, response.SimklHeaders, response.ResponseMessage.Headers);
        }

        internal static async Task<SimklResponse<TResponseContentType>> ExecuteSingleItemRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, CancellationToken cancellationToken = default)
            where TResponseContentType : class
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            TResponseContentType? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return SimklResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        internal static async Task<SimklListResponse<TResponseContentType>> ExecuteListRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, CancellationToken cancellationToken = default)
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonArrayAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return SimklListResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        internal static async Task<SimklPagedResponse<TResponseContentType>> ExecutePagedListRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, Func<uint?, uint?, RequestBase>? requestBuilder, CancellationToken cancellationToken = default)
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonArrayAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            var pagedResponse = SimklPagedResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);

            pagedResponse.Context = context;
            pagedResponse.RequestBuilder = requestBuilder;

            return pagedResponse;
        }

        private static async Task<RequestResponse> ExecuteRequestAsync(bool withContent, SimklContext context, RequestBase request,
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
                    await HandleErrorAsync(request, responseMessage, simklHeaders, false, cancellationToken).ConfigureAwait(false);
                }

                if (withContent)
                {
                    Stream responseContentStream = Stream.Null;

                    if (responseMessage.StatusCode != HttpStatusCode.NoContent && responseMessage.Content != null)
                    {
#if NET5_0_OR_GREATER
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage, cancellationToken).ConfigureAwait(false);
#else
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage).ConfigureAwait(false);
#endif
                    }

                    return new ContentRequestResponse
                    {
                        ResponseMessage = responseMessage,
                        ResponseContentStream = responseContentStream,
                        SimklHeaders = simklHeaders
                    };
                }

                return new RequestResponse
                {
                    ResponseMessage = responseMessage,
                    SimklHeaders = simklHeaders
                };
            }
            catch
            {
                responseMessage.Dispose();
                throw;
            }
        }

        private static void PrepareRequest(SimklContext context, RequestBase request)
        {
            request.Validate();
            request.BuildUri();
            AddRequiredQueryParameters(context, request);
            AddRequestMessageHeaders(context, request);
        }

        /// <summary>
        /// Appends the URL parameters, which Simkl requires on every request: <c>client_id</c>, <c>app-name</c> and <c>app-version</c>.
        /// </summary>
        private static void AddRequiredQueryParameters(SimklContext context, RequestBase request)
        {
            string requestUri = request.RequestUri?.OriginalString ?? string.Empty;
            char separator = requestUri.Contains('?') ? '&' : '?';

            string requiredQueryParameters = $"{Constants.Request.QueryParameters.ClientID}={Uri.EscapeDataString(context.ClientID)}"
                + $"&{Constants.Request.QueryParameters.AppName}={Uri.EscapeDataString(context.AppName)}"
                + $"&{Constants.Request.QueryParameters.AppVersion}={Uri.EscapeDataString(context.AppVersion)}";

            var relativeUri = new Uri($"{requestUri}{separator}{requiredQueryParameters}", UriKind.Relative);

            // Data files are on another host, so they get an absolute URI, which the HttpClient uses instead of its base address.
            request.RequestUri = request.IsDataRequest ? new Uri(context.BaseDataUri, relativeUri) : relativeUri;
        }

        private static void AddRequestMessageHeaders(SimklContext context, RequestBase request)
        {
            const string AuthenticationScheme = "Bearer";

            if (!string.IsNullOrWhiteSpace(context.UserAgent))
            {
                request.Headers.UserAgent.ParseAdd(context.UserAgent);
            }

            SimklOAuthRequirement oauthRequirement = request.OAuthRequirement;

            if (oauthRequirement == SimklOAuthRequirement.NotRequired)
            {
                return;
            }

            if (context.IgnoreOAuthIfOptional && (oauthRequirement == SimklOAuthRequirement.Optional
                || oauthRequirement == SimklOAuthRequirement.OptionalButMightBeRequired))
            {
                return;
            }

            if (context.Authorization is SimklAuthorization authorization && authorization.IsValid)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue(AuthenticationScheme, authorization.AccessToken);
            }
        }

#if NET5_0_OR_GREATER
        private static Task<Stream> GetResponseContentStreamAsync(HttpResponseMessage responseMessage, CancellationToken cancellationToken = default)
            => responseMessage.Content.ReadAsStreamAsync(cancellationToken);
#else
        private static Task<Stream> GetResponseContentStreamAsync(HttpResponseMessage responseMessage)
            => responseMessage.Content.ReadAsStreamAsync();
#endif
    }

    internal record class RequestResponse : IDisposable
    {
        internal required HttpResponseMessage ResponseMessage { get; init; }

        internal required SimklResponseHeaders SimklHeaders { get; init; }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
                ResponseMessage.Dispose();
        }
    }

    internal record class ContentRequestResponse : RequestResponse
    {
        internal required Stream ResponseContentStream { get; init; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                ResponseContentStream.Dispose();

            base.Dispose(disposing);
        }
    }
}
