namespace SimklNET
{
    internal abstract class SimklContext
    {
        private string _clientID = string.Empty;
        private string? _clientSecret;
        private string _userAgent = string.Empty;
        private string _appName = string.Empty;
        private string _appVersion = string.Empty;
        private HttpClientProvider? _httpClientProvider;

        internal string ID { get; }

        internal string ClientID
        {
            get => _clientID;

            set
            {
                ArgumentValidator.ThrowIfNullOrWhiteSpace(value, "client ID must not be null or empty or only whitespace", checkSpaces: true);
                _clientID = value;
            }
        }

        internal string? ClientSecret
        {
            get => _clientSecret;

            set
            {
                if (value != null)
                {
                    ArgumentValidator.ThrowIfNullOrWhiteSpace(value, "client secret must not be empty or only whitespace", checkSpaces: true);
                }
                _clientSecret = value;
            }
        }

        internal string AppName
        {
            get => _appName;

            set
            {
                ArgumentValidator.ThrowIfNullOrWhiteSpace(value, "app name must not be null or empty or only whitespace", checkSpaces: true);
                _appName = value;
            }
        }

        internal string AppVersion
        {
            get => _appVersion;

            set
            {
                ArgumentValidator.ThrowIfNullOrWhiteSpace(value, "app version must not be null or empty or only whitespace", checkSpaces: true);
                _appVersion = value;
            }
        }

        internal string RedirectUri { get; set; } = Constants.Api.RedirectUri;

        public string? OAuthAuthorizationCode { get; set; }

        public string? CodeVerifier { get; set; }

        public SimklAuthorization? Authorization { get; set; }

        public SimklDevice? Device { get; set; }

        /// <summary>
        /// Gets the state of the last authorization URL with the default state: 32 cryptographically random bytes, Base64url
        /// encoded. A new one is generated for each URL (<see cref="RenewAntiForgeryToken" />).
        /// </summary>
        public string AntiForgeryToken { get; private set; } = SimklPkce.GenerateCodeVerifier();

        /// <summary>Generates a new <see cref="AntiForgeryToken" />, so that no state is used for two authorizations.</summary>
        /// <returns>The new <see cref="AntiForgeryToken" />.</returns>
        internal string RenewAntiForgeryToken() => AntiForgeryToken = SimklPkce.GenerateCodeVerifier();

        public bool IgnoreOAuthIfOptional { get; set; }

        /// <summary>Provides access to the authentication module. See <seealso cref="SimklAuthModule" />.</summary>
        public SimklAuthModule Auth { get; }

        /// <summary>Provides access to the sync module. See <seealso cref="SimklSyncModule" />.</summary>
        public SimklSyncModule Sync { get; }

        /// <summary>Provides access to the trending module. See <seealso cref="SimklTrendingModule" />.</summary>
        public SimklTrendingModule Trending { get; }

        /// <summary>Provides access to the calendar module. See <seealso cref="SimklCalendarModule" />.</summary>
        public SimklCalendarModule Calendar { get; }

        /// <summary>Provides access to the redirect module. See <seealso cref="SimklRedirectModule" />.</summary>
        public SimklRedirectModule Redirect { get; }

        /// <summary>Provides access to the scrobble module. See <seealso cref="SimklScrobbleModule" />.</summary>
        public SimklScrobbleModule Scrobble { get; }

        /// <summary>Provides access to the playback module. See <seealso cref="SimklPlaybackModule" />.</summary>
        public SimklPlaybackModule Playback { get; }

        /// <summary>Provides access to the search module. See <seealso cref="SimklSearchModule" />.</summary>
        public SimklSearchModule Search { get; }

        /// <summary>Provides access to the custom lists module. See <seealso cref="SimklCustomListsModule" />.</summary>
        public SimklCustomListsModule CustomLists { get; }

        /// <summary>Provides access to the ratings module. See <seealso cref="SimklRatingsModule" />.</summary>
        public SimklRatingsModule Ratings { get; }

        /// <summary>Provides access to the users module. See <seealso cref="SimklUsersModule" />.</summary>
        public SimklUsersModule Users { get; }

        /// <summary>Provides access to the changes module. See <seealso cref="SimklChangesModule" />.</summary>
        public SimklChangesModule Changes { get; }

        /// <summary>Provides access to the TV module. See <seealso cref="SimklTVModule" />.</summary>
        public SimklTVModule TV { get; }

        /// <summary>Provides access to the anime module. See <seealso cref="SimklAnimeModule" />.</summary>
        public SimklAnimeModule Anime { get; }

        /// <summary>Provides access to the movies module. See <seealso cref="SimklMoviesModule" />.</summary>
        public SimklMoviesModule Movies { get; }

        public static SimklContext Create(string clientID, string? clientSecret = null, string? userAgent = null)
            => new SimklDefaultContext(clientID, clientSecret, userAgent);

        internal Uri BaseUri { get; set; }

        internal Uri BaseAuthorizationUri { get; set; }

        internal Uri BaseDataUri { get; set; }

        /// <summary>
        /// Gets or sets the provider of the HTTP clients. The default provider is created on first use, so that it isn't created
        /// for a context that gets another provider (e.g. with <c>AddSimklClient</c>).
        /// </summary>
        internal HttpClientProvider HttpClientProvider
        {
            get => LazyInitializer.EnsureInitialized(ref _httpClientProvider, static () => new DefaultHttpClientProvider())!;
            set => _httpClientProvider = value;
        }

        internal string UserAgent
        {
            get => _userAgent;

            set
            {
                // Simkl recommends descriptive user agents like "MyApp/1.0 (https://myapp.com)", so spaces are allowed.
                ArgumentValidator.ThrowIfNullOrWhiteSpace(value, "user agent must not be null or empty or only whitespace", checkSpaces: false);

                // It is checked here, so that an invalid value doesn't fail every request later.
                if (!IsValidUserAgent(value))
                    throw new ArgumentException("user agent must be a valid User-Agent header value, like \"MyApp/1.0 (https://myapp.com)\"", nameof(value));

                _userAgent = value;
            }
        }

        private static bool IsValidUserAgent(string value)
        {
            using var requestMessage = new HttpRequestMessage();
            return requestMessage.Headers.UserAgent.TryParseAdd(value);
        }

        protected SimklContext(string clientID, string? clientSecret, string? userAgent)
        {
            ID = Guid.NewGuid().ToString();
            ClientID = clientID;
            ClientSecret = clientSecret;
            AppName = Constants.Api.AppName;
            AppVersion = Constants.Api.AppVersion;
            BaseUri = new Uri(Constants.Api.BaseURL);
            BaseAuthorizationUri = new Uri(Constants.Api.BaseAuthorizationURL);
            BaseDataUri = new Uri(Constants.Api.BaseDataURL);

            UserAgent = !string.IsNullOrWhiteSpace(userAgent) ? userAgent! : Constants.Request.UserAgent;

            Auth = new SimklAuthModule(this);
            Sync = new SimklSyncModule(this);
            Trending = new SimklTrendingModule(this);
            Calendar = new SimklCalendarModule(this);
            Redirect = new SimklRedirectModule(this);
            Scrobble = new SimklScrobbleModule(this);
            Playback = new SimklPlaybackModule(this);
            Search = new SimklSearchModule(this);
            CustomLists = new SimklCustomListsModule(this);
            Ratings = new SimklRatingsModule(this);
            Users = new SimklUsersModule(this);
            Changes = new SimklChangesModule(this);
            TV = new SimklTVModule(this);
            Anime = new SimklAnimeModule(this);
            Movies = new SimklMoviesModule(this);
        }

        internal HttpClient GetHttpClient(bool followRedirects = true)
            => followRedirects ? HttpClientProvider.GetHttpClient(this) : HttpClientProvider.GetNonRedirectingHttpClient(this);
    }
}
