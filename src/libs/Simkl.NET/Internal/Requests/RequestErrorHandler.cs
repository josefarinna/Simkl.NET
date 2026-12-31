namespace SimklNET
{
    internal static partial class RequestHandler
    {
        private static async Task HandleErrorAsync(RequestBase request, HttpResponseMessage responseMessage, SimklResponseHeaders simklHeaders,
                                                   bool isInAuthorizationPolling, CancellationToken cancellationToken = default)
        {
            ExceptionParameters parameters = await ExceptionParameters.CreateAsync(request, responseMessage, simklHeaders,
                                                                                   isInAuthorizationPolling, cancellationToken).ConfigureAwait(false);

            throw CreateException(parameters);
        }

        private static SimklApiException CreateException(ExceptionParameters parameters)
        {
            if (parameters.IsInAuthorizationPolling)
                return CreateAuthorizationPollingException(parameters);

            if (parameters.Flags.IsAuthorizationRequest && CreateAuthorizationException(parameters) is SimklApiException authorizationException)
                return authorizationException;

            return parameters.StatusCode switch
            {
                Constants.StatusCodes.NotFound => CreateNotFoundException(parameters),
                Constants.StatusCodes.Conflict when parameters.RequestObjectType == SimklRequestObjectType.Scrobble
                    => new SimklApiConflictException(parameters.ErrorResponse?.Error == Constants.ScrobbleErrors.Empty
                        ? "Conflict - the item has no check-in and no running or paused playback"
                        : "Conflict - the item was already scrobbled in the last hour", parameters),
                _ => SimklApiException.Create(parameters)
            };
        }

        /// <summary>
        /// Maps errors of the <c>/oauth2/*</c> endpoints (RFC 6749 error envelope).
        /// Per RFC 6749, an invalid or expired code, refresh token or PKCE verifier (<c>invalid_grant</c>) and other request errors
        /// are reported as 400, invalid client credentials (<c>invalid_client</c>) as 401. Other status codes use the general handling.
        /// </summary>
        private static SimklApiException? CreateAuthorizationException(ExceptionParameters parameters)
        {
            if (parameters.Flags.IsDeviceRequest)
            {
                return parameters.StatusCode == Constants.StatusCodes.Unauthorized
                    ? new SimklApiAuthenticationDeviceException("Invalid client - unknown client ID or the app is not registered for AUTH V2", parameters)
                    : null;
            }

            return parameters.StatusCode switch
            {
                Constants.StatusCodes.BadRequest when parameters.Flags.IsAuthorizationTokenRequest
                    => new SimklApiAuthenticationOAuthException("Invalid grant - the code, refresh token or code verifier is invalid, expired or revoked", parameters),
                Constants.StatusCodes.BadRequest
                    => new SimklApiAuthenticationOAuthException("Invalid request", parameters),
                Constants.StatusCodes.Unauthorized
                    => new SimklApiAuthenticationOAuthException("Invalid client - client authentication failed", parameters),
                _ => null
            };
        }

        /// <summary>
        /// Maps errors while polling for a device authorization, which are not part of the normal polling loop
        /// (<c>authorization_pending</c> and <c>slow_down</c> are handled by the polling itself).
        /// </summary>
        private static SimklApiException CreateAuthorizationPollingException(ExceptionParameters parameters)
            => parameters.ErrorResponse?.Error switch
            {
                Constants.OAuthErrors.ExpiredToken => new SimklApiAuthenticationDeviceException("Expired - the device code is invalid or expired, restart the process", parameters),
                Constants.OAuthErrors.InvalidClient => new SimklApiAuthenticationDeviceException("Invalid client - unknown client ID or the app is not registered for AUTH V2", parameters),
                _ when parameters.StatusCode == Constants.StatusCodes.Unauthorized
                    => new SimklApiAuthenticationDeviceException("Invalid client - unknown client ID or the app is not registered for AUTH V2", parameters),
                _ when parameters.StatusCode == Constants.StatusCodes.BadRequest
                    => new SimklApiAuthenticationDeviceException("Device authorization failed", parameters),
                _ => SimklApiException.Create(parameters)
            };

        private static SimklApiNotFoundException CreateNotFoundException(ExceptionParameters parameters)
            => parameters.RequestObjectType switch
            {
                SimklRequestObjectType.Playback => new SimklApiNotFoundException($"Playback Not Found - no playback session with ID {parameters.ObjectID}", parameters),
                SimklRequestObjectType.Scrobble => new SimklApiNotFoundException("Item Not Found - Simkl could not match the IDs or the title of the scrobbled item", parameters),
                SimklRequestObjectType.CustomList => new SimklApiNotFoundException($"List Not Found - no custom list with ID {parameters.ObjectID}", parameters),
                SimklRequestObjectType.User => new SimklApiNotFoundException($"User Not Found - no user with ID {parameters.ObjectID}", parameters),
                _ => new SimklApiNotFoundException(GetNotFoundMessage(parameters.ReasonPhrase), parameters)
            };

        private static string GetNotFoundMessage(string reasonPhrase)
            => !string.IsNullOrWhiteSpace(reasonPhrase) ? $"Resource not found - Reason Phrase: {reasonPhrase}" : "Resource not found";
    }
}
