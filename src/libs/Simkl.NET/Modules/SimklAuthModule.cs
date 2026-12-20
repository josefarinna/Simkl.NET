namespace SimklNET
{
    /// <summary>
    /// Provides access to AUTH V2 authentication: the authorization code flow with PKCE and the device flow.
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/auth-v2">Simkl API Documentation - AUTH V2</see> section.</para>
    /// </summary>
    public sealed partial class SimklAuthModule
    {
        /// <summary>
        /// Gets or sets the redirect URI for the authorization code flow.
        /// <para>It must exactly match one of the redirect URIs registered for the app.</para>
        /// </summary>
        public string RedirectUri
        {
            get => _context.RedirectUri;
            set => _context.RedirectUri = value;
        }

        /// <summary>
        /// Creates a new authorization URL, which the user opens in a browser to approve the app.
        /// Uses the current <see cref="SimklClient.ClientID" /> and <see cref="RedirectUri" />.
        /// <para>The code verifier of <paramref name="pkce" /> is stored in <see cref="SimklClient.CodeVerifier" />.</para>
        /// </summary>
        /// <param name="pkce">The PKCE challenge, created with <see cref="SimklPkce.Create(int)" />.</param>
        /// <param name="scope">The requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</param>
        /// <param name="state">An optional value, which Simkl sends back to the redirect URI, to protect against CSRF.</param>
        /// <returns>The created authorization URL.</returns>
        /// <exception cref="ArgumentException">Thrown, if the client ID, the redirect URI, the code challenge or the state is not valid.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given PKCE challenge is null.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public string CreateAuthorizationUrl(SimklPkceChallenge pkce, SimklAccessScope? scope = null, string? state = null)
            => CreateAuthorizationUrl(_context.ClientID, RedirectUri, pkce, scope, state);

        /// <summary>
        /// Creates a new authorization URL, which the user opens in a browser to approve the app.
        /// <para>The code verifier of <paramref name="pkce" /> is stored in <see cref="SimklClient.CodeVerifier" />.</para>
        /// </summary>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="redirectUri">The redirect URI, which must match one of the redirect URIs registered for the app.</param>
        /// <param name="pkce">The PKCE challenge, created with <see cref="SimklPkce.Create(int)" />.</param>
        /// <param name="scope">The requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</param>
        /// <param name="state">An optional value, which Simkl sends back to the redirect URI, to protect against CSRF.</param>
        /// <returns>The created authorization URL.</returns>
        /// <exception cref="ArgumentException">Thrown, if the client ID, the redirect URI, the code challenge or the state is not valid.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given PKCE challenge is null.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public string CreateAuthorizationUrl(string clientID, string redirectUri, SimklPkceChallenge pkce, SimklAccessScope? scope = null, string? state = null)
            => CreateAuthorizationUrlImpl(pkce, clientID, redirectUri, scope, state);

        /// <summary>
        /// Creates a new authorization URL with a new <see cref="SimklClient.AntiForgeryToken" /> as state: read it after creating the URL
        /// and check that the state of the redirect equals it.
        /// Uses the current <see cref="SimklClient.ClientID" /> and <see cref="RedirectUri" />.
        /// <para>The code verifier of <paramref name="pkce" /> is stored in <see cref="SimklClient.CodeVerifier" />.</para>
        /// </summary>
        /// <param name="pkce">The PKCE challenge, created with <see cref="SimklPkce.Create(int)" />.</param>
        /// <param name="scope">The requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</param>
        /// <returns>The created authorization URL.</returns>
        /// <exception cref="ArgumentException">Thrown, if the client ID, the redirect URI or the code challenge is not valid.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given PKCE challenge is null.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public string CreateAuthorizationUrlWithDefaultState(SimklPkceChallenge pkce, SimklAccessScope? scope = null)
            => CreateAuthorizationUrl(_context.ClientID, RedirectUri, pkce, scope, _context.RenewAntiForgeryToken());

        /// <summary>
        /// Creates a new authorization URL with a new <see cref="SimklClient.AntiForgeryToken" /> as state: read it after creating the URL
        /// and check that the state of the redirect equals it.
        /// <para>The code verifier of <paramref name="pkce" /> is stored in <see cref="SimklClient.CodeVerifier" />.</para>
        /// </summary>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="redirectUri">The redirect URI, which must match one of the redirect URIs registered for the app.</param>
        /// <param name="pkce">The PKCE challenge, created with <see cref="SimklPkce.Create(int)" />.</param>
        /// <param name="scope">The requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</param>
        /// <returns>The created authorization URL.</returns>
        /// <exception cref="ArgumentException">Thrown, if the client ID, the redirect URI or the code challenge is not valid.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given PKCE challenge is null.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public string CreateAuthorizationUrlWithDefaultState(string clientID, string redirectUri, SimklPkceChallenge pkce, SimklAccessScope? scope = null)
            => CreateAuthorizationUrl(clientID, redirectUri, pkce, scope, _context.RenewAntiForgeryToken());

        /// <summary>
        /// Exchanges the authorization code for an access token.
        /// Uses <see cref="SimklClient.OAuthAuthorizationCode" />, <see cref="SimklClient.CodeVerifier" />, <see cref="SimklClient.ClientID" />,
        /// <see cref="SimklClient.ClientSecret" /> and <see cref="RedirectUri" />.
        /// <para>On success, <see cref="SimklClient.Authorization" /> is set to the new authorization.</para>
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationOAuthException">Thrown, if the code, the code verifier or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> GetAuthorizationAsync(CancellationToken cancellationToken = default)
            => GetAuthorizationAsync(_context.OAuthAuthorizationCode!, _context.CodeVerifier!, cancellationToken);

        /// <summary>
        /// Exchanges the given authorization code for an access token.
        /// Uses <see cref="SimklClient.ClientID" />, <see cref="SimklClient.ClientSecret" /> and <see cref="RedirectUri" />.
        /// <para>On success, <see cref="SimklClient.Authorization" /> is set to the new authorization.</para>
        /// </summary>
        /// <param name="code">The authorization code, which Simkl sent to the redirect URI. It is single-use and expires after 10 minutes.</param>
        /// <param name="codeVerifier">The PKCE code verifier, which belongs to the code challenge of the authorization URL.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationOAuthException">Thrown, if the code, the code verifier or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> GetAuthorizationAsync(string code, string codeVerifier, CancellationToken cancellationToken = default)
            => GetAuthorizationAsync(code, codeVerifier, _context.ClientID, _context.ClientSecret, RedirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the given authorization code for an access token.
        /// <para>On success, <see cref="SimklClient.Authorization" /> is set to the new authorization.</para>
        /// </summary>
        /// <param name="code">The authorization code, which Simkl sent to the redirect URI. It is single-use and expires after 10 minutes.</param>
        /// <param name="codeVerifier">The PKCE code verifier, which belongs to the code challenge of the authorization URL.</param>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="clientSecret">The Simkl client secret. Only for apps registered as "Server apps &amp; services".</param>
        /// <param name="redirectUri">The redirect URI, which must match the one of the authorization URL exactly.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationOAuthException">Thrown, if the code, the code verifier or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-pkce">Simkl API Documentation: Authorization code with PKCE</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> GetAuthorizationAsync(string code, string codeVerifier, string clientID, string? clientSecret,
            string redirectUri, CancellationToken cancellationToken = default)
            => GetAuthorizationImplAsync(code, codeVerifier, clientID, clientSecret, redirectUri, cancellationToken);

        /// <summary>
        /// Requests a device code for the device flow, for devices without a usable browser, such as TVs or consoles.
        /// Uses <see cref="SimklClient.ClientID" />.
        /// <para>Show <see cref="SimklDevice.UserCode" /> and <see cref="SimklDevice.VerificationUri" /> to the user, then call <see cref="PollForAuthorizationAsync(CancellationToken)" />.</para>
        /// <para>On success, <see cref="SimklClient.Device" /> is set to the new device.</para>
        /// </summary>
        /// <param name="scope">The requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklDevice" />.</returns>
        /// <exception cref="SimklApiAuthenticationDeviceException">Thrown, if the client ID is unknown or not registered for AUTH V2.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-device">Simkl API Documentation: Device code</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklDevice>> GenerateDeviceAsync(SimklAccessScope? scope = null, CancellationToken cancellationToken = default)
            => GenerateDeviceAsync(_context.ClientID, scope, cancellationToken);

        /// <summary>
        /// Requests a device code for the device flow, for devices without a usable browser, such as TVs or consoles.
        /// <para>Show <see cref="SimklDevice.UserCode" /> and <see cref="SimklDevice.VerificationUri" /> to the user, then call <see cref="PollForAuthorizationAsync(CancellationToken)" />.</para>
        /// <para>On success, <see cref="SimklClient.Device" /> is set to the new device.</para>
        /// </summary>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="scope">The requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklDevice" />.</returns>
        /// <exception cref="SimklApiAuthenticationDeviceException">Thrown, if the client ID is unknown or not registered for AUTH V2.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-device">Simkl API Documentation: Device code</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklDevice>> GenerateDeviceAsync(string clientID, SimklAccessScope? scope = null, CancellationToken cancellationToken = default)
            => GenerateDeviceImplAsync(clientID, scope, cancellationToken);

        /// <summary>
        /// Polls for the access token of <see cref="SimklClient.Device" />, until the user approves the device code or it expires.
        /// Uses <see cref="SimklClient.ClientID" /> and <see cref="SimklClient.ClientSecret" />.
        /// <para>The interval of the device is respected, and increased by 5 seconds when Simkl answers <c>slow_down</c>.</para>
        /// <para>On success, <see cref="SimklClient.Authorization" /> is set to the new authorization.</para>
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationDeviceException">Thrown, if the device code expired or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-device">Simkl API Documentation: Device code</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> PollForAuthorizationAsync(CancellationToken cancellationToken = default)
            => PollForAuthorizationAsync(_context.Device!, cancellationToken);

        /// <summary>
        /// Polls for the access token of the given device, until the user approves the device code or it expires.
        /// Uses <see cref="SimklClient.ClientID" /> and <see cref="SimklClient.ClientSecret" />.
        /// <para>The interval of the device is respected, and increased by 5 seconds when Simkl answers <c>slow_down</c>.</para>
        /// <para>On success, <see cref="SimklClient.Authorization" /> is set to the new authorization.</para>
        /// </summary>
        /// <param name="device">The device, returned by <see cref="GenerateDeviceAsync(SimklAccessScope?, CancellationToken)" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationDeviceException">Thrown, if the device code expired or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-device">Simkl API Documentation: Device code</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> PollForAuthorizationAsync(SimklDevice device, CancellationToken cancellationToken = default)
            => PollForAuthorizationAsync(device, _context.ClientID, _context.ClientSecret, cancellationToken);

        /// <summary>
        /// Polls for the access token of the given device, until the user approves the device code or it expires.
        /// <para>The interval of the device is respected, and increased by 5 seconds when Simkl answers <c>slow_down</c>.</para>
        /// <para>On success, <see cref="SimklClient.Authorization" /> is set to the new authorization.</para>
        /// </summary>
        /// <param name="device">The device, returned by <see cref="GenerateDeviceAsync(SimklAccessScope?, CancellationToken)" />.</param>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="clientSecret">The Simkl client secret. Only for apps registered as "Server apps &amp; services".</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationDeviceException">Thrown, if the device code expired or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-device">Simkl API Documentation: Device code</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> PollForAuthorizationAsync(SimklDevice device, string clientID, string? clientSecret,
            CancellationToken cancellationToken = default)
            => PollForAuthorizationImplAsync(device, clientID, clientSecret, cancellationToken);

        /// <summary>
        /// Exchanges the refresh token of <see cref="SimklClient.Authorization" /> for a new access token.
        /// Uses <see cref="SimklClient.ClientID" /> and <see cref="SimklClient.ClientSecret" />.
        /// <para>The refresh token is not rotated, so the same refresh token stays valid. On success, <see cref="SimklClient.Authorization" /> is updated.</para>
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationOAuthException">Thrown, if the refresh token is invalid, expired or revoked, or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-tokens">Simkl API Documentation: Tokens and refresh</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> RefreshAuthorizationAsync(CancellationToken cancellationToken = default)
            => RefreshAuthorizationAsync(_context.Authorization?.RefreshToken!, cancellationToken);

        /// <summary>
        /// Exchanges the given refresh token for a new access token.
        /// Uses <see cref="SimklClient.ClientID" /> and <see cref="SimklClient.ClientSecret" />.
        /// <para>The refresh token is not rotated, so the same refresh token stays valid. On success, <see cref="SimklClient.Authorization" /> is updated.</para>
        /// </summary>
        /// <param name="refreshToken">The refresh token.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationOAuthException">Thrown, if the refresh token is invalid, expired or revoked, or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-tokens">Simkl API Documentation: Tokens and refresh</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> RefreshAuthorizationAsync(string refreshToken, CancellationToken cancellationToken = default)
            => RefreshAuthorizationAsync(refreshToken, _context.ClientID, _context.ClientSecret, cancellationToken);

        /// <summary>
        /// Exchanges the given refresh token for a new access token.
        /// <para>The refresh token is not rotated, so the same refresh token stays valid. On success, <see cref="SimklClient.Authorization" /> is updated.</para>
        /// </summary>
        /// <param name="refreshToken">The refresh token.</param>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="clientSecret">The Simkl client secret. Only for apps registered as "Server apps &amp; services".</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the new <see cref="SimklAuthorization" />.</returns>
        /// <exception cref="SimklApiAuthenticationOAuthException">Thrown, if the refresh token is invalid, expired or revoked, or the client is not valid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/oauth2-tokens">Simkl API Documentation: Tokens and refresh</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAuthorization>> RefreshAuthorizationAsync(string refreshToken, string clientID, string? clientSecret,
            CancellationToken cancellationToken = default)
            => RefreshAuthorizationImplAsync(refreshToken, clientID, clientSecret, cancellationToken);

        /// <summary>
        /// Revokes the access token of <see cref="SimklClient.Authorization" />, which also revokes its refresh token.
        /// Uses <see cref="SimklClient.ClientID" /> and <see cref="SimklClient.ClientSecret" />.
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse" />. Simkl always answers with success, also for unknown tokens.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/simkl/oauth2-revoke">Simkl API Documentation: Revoke token</see></para>
        /// </remarks>
        public Task<SimklResponse> RevokeAuthorizationAsync(CancellationToken cancellationToken = default)
            => RevokeAuthorizationAsync(_context.Authorization?.AccessToken!, SimklTokenTypeHint.AccessToken, cancellationToken);

        /// <summary>
        /// Revokes the given access token or refresh token. Revoking either token of a grant revokes both.
        /// Uses <see cref="SimklClient.ClientID" /> and <see cref="SimklClient.ClientSecret" />.
        /// </summary>
        /// <param name="token">The access token or refresh token to revoke.</param>
        /// <param name="tokenTypeHint">An optional hint about the type of <paramref name="token" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse" />. Simkl always answers with success, also for unknown tokens.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/simkl/oauth2-revoke">Simkl API Documentation: Revoke token</see></para>
        /// </remarks>
        public Task<SimklResponse> RevokeAuthorizationAsync(string token, SimklTokenTypeHint? tokenTypeHint = null, CancellationToken cancellationToken = default)
            => RevokeAuthorizationAsync(token, tokenTypeHint, _context.ClientID, _context.ClientSecret, cancellationToken);

        /// <summary>Revokes the given access token or refresh token. Revoking either token of a grant revokes both.</summary>
        /// <param name="token">The access token or refresh token to revoke.</param>
        /// <param name="tokenTypeHint">An optional hint about the type of <paramref name="token" />.</param>
        /// <param name="clientID">The Simkl client ID.</param>
        /// <param name="clientSecret">The Simkl client secret. Only for apps registered as "Server apps &amp; services".</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse" />. Simkl always answers with success, also for unknown tokens.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if a text value of the request (e.g. the client ID, the code or the token) is empty or not valid.</exception>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/simkl/oauth2-revoke">Simkl API Documentation: Revoke token</see></para>
        /// </remarks>
        public Task<SimklResponse> RevokeAuthorizationAsync(string token, SimklTokenTypeHint? tokenTypeHint, string clientID, string? clientSecret,
            CancellationToken cancellationToken = default)
            => RevokeAuthorizationImplAsync(token, tokenTypeHint, clientID, clientSecret, cancellationToken);
    }
}
