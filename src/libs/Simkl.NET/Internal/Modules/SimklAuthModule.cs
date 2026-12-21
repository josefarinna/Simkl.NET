namespace SimklNET
{
    public sealed partial class SimklAuthModule
    {
        private readonly SimklContext _context;

        internal SimklAuthModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private string CreateAuthorizationUrlImpl(SimklPkceChallenge pkce, string clientID, string redirectUri, SimklAccessScope? scope, string? state)
        {
            ArgumentValidator.ThrowIfNull(pkce);

            string authorizationUrl = RequestHandler.CreateAuthorizationUrl(_context, clientID, redirectUri, pkce.CodeChallenge, scope, state);

            // The verifier is needed later to exchange the authorization code.
            _context.CodeVerifier = pkce.CodeVerifier;

            return authorizationUrl;
        }

        private string CreateAuthorizationUrlWithDefaultStateImpl(SimklPkceChallenge pkce, string clientID, string redirectUri, SimklAccessScope? scope)
        {
            string state = SimklPkce.GenerateCodeVerifier();
            string authorizationUrl = CreateAuthorizationUrlImpl(pkce, clientID, redirectUri, scope, state);

            // Like the code verifier, the state is only stored for a created URL: invalid arguments keep the state of the last URL.
            _context.AntiForgeryToken = state;

            return authorizationUrl;
        }

        private Task<SimklResponse<SimklAuthorization>> GetAuthorizationImplAsync(string code, string codeVerifier, string clientID, string? clientSecret,
            string redirectUri, CancellationToken cancellationToken = default)
        {
            var request = new AuthorizationRequest
            {
                SimklAuthorizationPost = new SimklAuthorizationPost
                {
                    Code = code,
                    CodeVerifier = codeVerifier,
                    ClientID = clientID,
                    ClientSecret = clientSecret,
                    RedirectUri = redirectUri
                },
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationTokenRequest = true }
            };

            return RequestHandler.GetAuthorizationAsync(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklAuthorization>> RefreshAuthorizationImplAsync(string refreshToken, string clientID, string? clientSecret,
            CancellationToken cancellationToken = default)
        {
            var request = new AuthorizationRefreshRequest
            {
                SimklAuthorizationRefreshPost = new SimklAuthorizationRefreshPost
                {
                    RefreshToken = refreshToken,
                    ClientID = clientID,
                    ClientSecret = clientSecret
                },
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationTokenRequest = true }
            };

            return RequestHandler.RefreshAuthorizationAsync(_context, request, cancellationToken);
        }

        private Task<SimklResponse> RevokeAuthorizationImplAsync(string token, SimklTokenTypeHint? tokenTypeHint, string clientID, string? clientSecret,
            CancellationToken cancellationToken = default)
        {
            var request = new AuthorizationRevokeRequest
            {
                SimklAuthorizationRevokePost = new SimklAuthorizationRevokePost
                {
                    Token = token,
                    TokenTypeHint = tokenTypeHint,
                    ClientID = clientID,
                    ClientSecret = clientSecret
                },
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationRevokeRequest = true }
            };

            return RequestHandler.RevokeAuthorizationAsync(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklDevice>> GenerateDeviceImplAsync(string clientID, SimklAccessScope? scope, CancellationToken cancellationToken = default)
        {
            var request = new DeviceRequest
            {
                SimklDevicePost = new SimklDevicePost
                {
                    ClientID = clientID,
                    Scope = scope
                },
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsDeviceRequest = true }
            };

            return RequestHandler.GetDeviceAsync(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklAuthorization>> PollForAuthorizationImplAsync(SimklDevice device, string clientID, string? clientSecret,
            CancellationToken cancellationToken = default)
        {
            var request = new AuthorizationPollRequest
            {
                SimklAuthorizationPollPost = new SimklAuthorizationPollPost
                {
                    Device = device,
                    ClientID = clientID,
                    ClientSecret = clientSecret
                },
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationTokenRequest = true }
            };

            return RequestHandler.PollForAuthorizationAsync(_context, request, device, cancellationToken);
        }
    }
}
