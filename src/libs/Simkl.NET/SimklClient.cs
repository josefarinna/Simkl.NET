namespace SimklNET
{
    /// <summary>
    /// Provides access to all functionality of this library.
    /// <para>Provides the only access to all of the library's modules.</para>
    /// </summary>
    public sealed partial class SimklClient
    {
        /// <summary>Gets or sets the Simkl Client ID. See also <seealso cref="ClientSecret" />.</summary>
        public string ClientID
        {
            get => _context.ClientID;
            set => _context.ClientID = value;
        }

        /// <summary>
        /// Gets or sets the Simkl Client Secret. See also <seealso cref="ClientID" />.
        /// <para>Only apps registered as "Server apps &amp; services" have a client secret. Never ship it inside an app users install.</para>
        /// </summary>
        public string? ClientSecret
        {
            get => _context.ClientSecret;
            set => _context.ClientSecret = value;
        }

        /// <summary>
        /// Gets or sets the app name, which will be sent as <c>app-name</c> query parameter in all API requests.
        /// <para>Simkl requires a short, lowercase identifier for your app (e.g. <c>my-app-name</c>).</para>
        /// </summary>
        public string AppName
        {
            get => _context.AppName;
            set => _context.AppName = value;
        }

        /// <summary>
        /// Gets or sets the app version, which will be sent as <c>app-version</c> query parameter in all API requests.
        /// <para>Simkl requires the current version of your app (e.g. <c>1.0</c>).</para>
        /// <para>If not set, the version of this library is sent.</para>
        /// </summary>
        public string AppVersion
        {
            get => _context.AppVersion;
            set => _context.AppVersion = value;
        }

        /// <summary>Gets or sets the PKCE code verifier.</summary>
        public string? CodeVerifier
        {
            get => _context.CodeVerifier;
            set => _context.CodeVerifier = value;
        }

        /// <summary>Gets or sets the Simkl Authorization information. See also <seealso cref="SimklAuthorization" />.</summary>
        public SimklAuthorization? Authorization
        {
            get => _context.Authorization;
            set => _context.Authorization = value;
        }

        /// <summary>Gets or sets the OAuth authorization code.</summary>
        public string? OAuthAuthorizationCode
        {
            get => _context.OAuthAuthorizationCode;
            set => _context.OAuthAuthorizationCode = value;
        }

        /// <summary>Gets or sets the Simkl Device information for Device authentication. See also <see cref="SimklDevice" />.</summary>
        public SimklDevice? Device
        {
            get => _context.Device;
            set => _context.Device = value;
        }

        /// <summary>
        /// Gets the state of the last authorization URL created with the default state (<see cref="SimklAuthModule.CreateAuthorizationUrlWithDefaultState(SimklPkceChallenge, SimklAccessScope?)" />),
        /// which the state of the redirect must equal. A new cryptographically random state is generated for each URL, so read it after
        /// creating the URL.
        /// </summary>
        public string AntiForgeryToken => _context.AntiForgeryToken;

        /// <summary>Gets or sets, whether authorization should be ignored, if it is optional. This is disabled by default.</summary>
        public bool IgnoreOAuthIfOptional
        {
            get => _context.IgnoreOAuthIfOptional;
            set => _context.IgnoreOAuthIfOptional = value;
        }

        /// <summary>
        /// Gets or sets the User Agent that will be used in all API requests.
        /// <para>Simkl requires a descriptive identifier for your app, ideally <c>name/version</c>.</para>
        /// </summary>
        /// <exception cref="ArgumentException">Thrown, if the value is empty or not a valid <c>User-Agent</c> header value.</exception>
        public string UserAgent
        {
            get => _context.UserAgent;
            set => _context.UserAgent = value;
        }

        /// <summary>Provides access to the authentication module. See <seealso cref="SimklAuthModule" />.</summary>
        public SimklAuthModule Auth => _context.Auth;

        /// <summary>Provides access to the sync module. See <seealso cref="SimklSyncModule" />.</summary>
        public SimklSyncModule Sync => _context.Sync;

        /// <summary>Provides access to the trending module. See <seealso cref="SimklTrendingModule" />.</summary>
        public SimklTrendingModule Trending => _context.Trending;

        /// <summary>Provides access to the calendar module. See <seealso cref="SimklCalendarModule" />.</summary>
        public SimklCalendarModule Calendar => _context.Calendar;

        /// <summary>Provides access to the redirect module. See <seealso cref="SimklRedirectModule" />.</summary>
        public SimklRedirectModule Redirect => _context.Redirect;

        /// <summary>Provides access to the scrobble module. See <seealso cref="SimklScrobbleModule" />.</summary>
        public SimklScrobbleModule Scrobble => _context.Scrobble;

        /// <summary>Provides access to the playback module. See <seealso cref="SimklPlaybackModule" />.</summary>
        public SimklPlaybackModule Playback => _context.Playback;

        /// <summary>Provides access to the search module. See <seealso cref="SimklSearchModule" />.</summary>
        public SimklSearchModule Search => _context.Search;

        /// <summary>Provides access to the custom lists module. See <seealso cref="SimklCustomListsModule" />.</summary>
        public SimklCustomListsModule CustomLists => _context.CustomLists;

        /// <summary>Provides access to the ratings module. See <seealso cref="SimklRatingsModule" />.</summary>
        public SimklRatingsModule Ratings => _context.Ratings;

        /// <summary>Provides access to the users module. See <seealso cref="SimklUsersModule" />.</summary>
        public SimklUsersModule Users => _context.Users;

        /// <summary>Provides access to the changes module. See <seealso cref="SimklChangesModule" />.</summary>
        public SimklChangesModule Changes => _context.Changes;

        /// <summary>Provides access to the TV module. See <seealso cref="SimklTVModule" />.</summary>
        public SimklTVModule TV => _context.TV;

        /// <summary>Provides access to the anime module. See <seealso cref="SimklAnimeModule" />.</summary>
        public SimklAnimeModule Anime => _context.Anime;

        /// <summary>Provides access to the movies module. See <seealso cref="SimklMoviesModule" />.</summary>
        public SimklMoviesModule Movies => _context.Movies;

        /// <summary>
        /// Create the a <see cref="SimklClient" /> with the given <paramref name="clientID" /> and <paramref name="clientSecret" />.
        /// </summary>
        /// <param name="clientID">The Simkl Client ID to be used in the <see cref="SimklClient" />.</param>
        /// <param name="clientSecret">The Simkl Client Secret to be used in the <see cref="SimklClient" />.</param>
        /// <param name="userAgent">The User Agent to be used in the <see cref="SimklClient" />. If null, the default one of the library is used.</param>
        /// <returns>A <see cref="SimklClient" /> instance.</returns>
        /// <exception cref="ArgumentException">Thrown, if the client ID, the client secret or the user agent is not valid.</exception>
        public static SimklClient Create(string clientID, string? clientSecret = null, string? userAgent = null) => new(new SimklDefaultContext(clientID, clientSecret, userAgent));

        /// <summary>Initializes a new instance of the <see cref="SimklClient" /> class.</summary>
        /// <param name="clientID">The Simkl Client ID. See <seealso cref="ClientID" />.</param>
        /// <param name="clientSecret">The Simkl Client Secret. See <seealso cref="ClientSecret" />.</param>
        /// <param name="userAgent">The User Agent that will be used in all API requests. If null, the default one of the library is used.</param>
        /// <exception cref="ArgumentException">Thrown, if the client ID, the client secret or the user agent is not valid.</exception>
        public SimklClient(string clientID, string? clientSecret = null, string? userAgent = null)
            : this(new SimklDefaultContext(clientID, clientSecret, userAgent))
        {
        }
    }
}
