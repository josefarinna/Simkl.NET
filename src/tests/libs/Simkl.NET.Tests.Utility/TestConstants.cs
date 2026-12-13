namespace SimklNET
{
    public static class TestConstants
    {
        public const string ClientID = "simklClientID";
        public const string ClientSecret = "simklClientSecret";
        public const string MockAccessToken = "simkl_at_mockAccessToken";
        public const string MockRefreshToken = "simkl_rt_mockRefreshToken";
        public const string RedirectURI = "urn:ietf:wg:oauth:2.0:oob";
        public const string MockDeviceCode = "mockDeviceCode";
        public const string MockUserCode = "ABCD-EFGH";
        public const string DeviceVerificationUri = "https://simkl.com/pin";
        public const string DeviceVerificationUriComplete = "https://simkl.com/pin?user_code=ABCD-EFGH";
        public const uint DeviceExpiresIn = 900;
        public const uint DeviceInterval = 5;
        private static readonly object LockObject = new();
        private static SimklDevice? _mockDevice;
        private static DateTime _mockDeviceLastCreated;
        private static SimklAuthorization? _mockAuthorization;
        private static DateTime _mockAuthorizationLastCreated;

        public static SimklDevice MockDevice
        {
            get
            {
                lock (LockObject)
                {
                    if (_mockDevice == null || DateTime.UtcNow - _mockDeviceLastCreated > TimeSpan.FromSeconds(5))
                    {
                        _mockDevice = new SimklDevice
                        {
                            DeviceCode = MockDeviceCode,
                            UserCode = MockUserCode,
                            VerificationUri = DeviceVerificationUri,
                            VerificationUriComplete = DeviceVerificationUriComplete,
                            ExpiresIn = DeviceExpiresIn,
                            Interval = DeviceInterval
                        };
                        _mockDeviceLastCreated = DateTime.UtcNow;
                    }
                    return _mockDevice;
                }
            }
        }

        public static SimklAuthorization MockAuthorization
        {
            get
            {
                lock (LockObject)
                {
                    if (_mockAuthorization == null || DateTime.UtcNow - _mockAuthorizationLastCreated > TimeSpan.FromSeconds(5))
                    {
                        _mockAuthorization = new SimklAuthorization
                        {
                            CreatedAt = (ulong)new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds(),
                            AccessToken = MockAccessToken,
                            ExpiresIn = SimklAuthorization.DefaultExpiresInSeconds,
                            RefreshToken = MockRefreshToken,
                            Scope = SimklAccessScope.ReadWrite,
                            TokenType = SimklAccessTokenType.Bearer
                        };
                        _mockAuthorizationLastCreated = DateTime.UtcNow;
                    }
                    return _mockAuthorization;
                }
            }
        }

        public static class Movies
        {
            public const uint SimklMovieID = 1015859U;

            public static readonly SimklIDs MovieIDs = new()
            {
                Simkl = SimklMovieID,
                Slug = "dune-part-two",
                IMDB = "tt15239678",
                TMDB = "693134"
            };
        }

        public static class Shows
        {
            public const uint SimklShowID = 1411674U;

            public static readonly SimklIDs ShowIDs = new()
            {
                Simkl = SimklShowID,
                Slug = "the-last-of-us",
                IMDB = "tt3581920",
                TMDB = "100088",
                TVDB = "392256"
            };
        }

        public static class Anime
        {
            public const uint SimklAnimeID = 39687U;

            public static readonly SimklIDs AnimeIDs = new()
            {
                Simkl = SimklAnimeID,
                Slug = "attack-on-titan",
                MAL = "16498",
                AniDB = "9541"
            };
        }

        public static class Playback
        {
            public const uint PlaybackID = 7234U;
        }
    }
}
