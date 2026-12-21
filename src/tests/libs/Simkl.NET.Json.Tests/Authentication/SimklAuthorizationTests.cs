namespace SimklNET.Json.Authentication
{
    public sealed class SimklAuthorizationTests
    {
        private const uint EXPIRES_IN_SECONDS = SimklAuthorization.DefaultExpiresInSeconds;
        private const string ACCESS_TOKEN = "accessToken";
        private const string REFRESH_TOKEN = "refreshToken";
        private readonly DateTime CreatedAt = new(2017, 2, 23, 22, 42, 21, DateTimeKind.Utc);

        [Fact]
        public void TestSimklAuthorizationConstructor()
        {
            DateTime utcNow = DateTime.UtcNow;
            var authorization = new SimklAuthorization();

            authorization.AccessToken.ShouldBeNull();
            authorization.RefreshToken.ShouldBeNull();
            authorization.ExpiresIn.ShouldBeNull();
            authorization.ExpiresInSeconds.ShouldBe(0U);

            // Simkl does not return the creation time of a token, so the creation time of the instance is used.
            authorization.CreatedAt.ShouldNotBeNull();
            authorization.CreatedAtDateTime.ShouldBe(utcNow, TimeSpan.FromSeconds(2));
            authorization.Scope.ShouldBeNull();
            authorization.TokenType.ShouldBeNull();
            authorization.IsExpired.ShouldBeTrue();
            authorization.IsValid.ShouldBeFalse();
            authorization.IsRefreshPossible.ShouldBeFalse();
            authorization.IgnoreExpiration.ShouldBeFalse();

            authorization.AsBearerToken().ShouldBe("Bearer invalid access token");
        }

        [Fact]
        public async Task TestSimklAuthorizationFromJson()
        {
            SimklAuthorization? authorization = await TestUtility.DeserializeJsonAsync<SimklAuthorization>("Authentication\\authorization.json");

            authorization.ShouldNotBeNull();

            authorization.AccessToken.ShouldBe(TestConstants.MockAccessToken);
            authorization.RefreshToken.ShouldBe(TestConstants.MockRefreshToken);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldNotBeNull();
            authorization.CreatedAtDateTime.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            authorization.Scope.ShouldBe(SimklAccessScope.ReadWrite);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeTrue();
            authorization.IgnoreExpiration.ShouldBeFalse();

            authorization.AsBearerToken().ShouldBe($"Bearer {TestConstants.MockAccessToken}");
        }

        [Fact]
        public void TestSimklAuthorizationIsValid()
        {
            var authorization = new SimklAuthorization();

            authorization.IsValid.ShouldBeFalse();

            authorization.AccessToken = string.Empty;
            authorization.IsValid.ShouldBeFalse();

            authorization.AccessToken = "access token";
            authorization.IsValid.ShouldBeFalse();

            authorization.AccessToken = "accessToken";
            authorization.IsValid.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklAuthorizationIsRefreshPossible()
        {
            var authorization = new SimklAuthorization();

            authorization.IsRefreshPossible.ShouldBeFalse();

            authorization.RefreshToken = string.Empty;
            authorization.IsRefreshPossible.ShouldBeFalse();

            authorization.RefreshToken = "refresh token";
            authorization.IsRefreshPossible.ShouldBeFalse();

            authorization.RefreshToken = "refreshToken";
            authorization.IsRefreshPossible.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklAuthorizationIsExpired()
        {
            var origin = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime utcNow = DateTime.UtcNow;

            long utcNowSeconds = utcNow.Ticks / TimeSpan.TicksPerSecond;
            long originSeconds = origin.Ticks / TimeSpan.TicksPerSecond;
            long differenceSeconds = utcNowSeconds - originSeconds;

            var authorization = new SimklAuthorization
            {
                CreatedAt = (ulong)differenceSeconds
            };

            authorization.IsExpired.ShouldBeTrue();

            authorization.AccessToken = string.Empty;
            authorization.IsExpired.ShouldBeTrue();

            authorization.AccessToken = "access token";
            authorization.IsExpired.ShouldBeTrue();

            authorization.AccessToken = "accessToken";
            authorization.IsExpired.ShouldBeTrue();

            authorization.ExpiresIn = 1;
            authorization.IsExpired.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklAuthorizationIsExpiredWithIgnoreExpiration()
        {
            var authorization = new SimklAuthorization
            {
                IgnoreExpiration = true,
                ExpiresIn = 0
            };

            authorization.IsExpired.ShouldBeTrue();

            authorization.AccessToken = string.Empty;
            authorization.IsExpired.ShouldBeTrue();

            authorization.AccessToken = "access token";
            authorization.IsExpired.ShouldBeTrue();

            authorization.AccessToken = "accessToken";
            authorization.IsExpired.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklAuthorizationCreatedAtDateTime()
        {
            var authorization = new SimklAuthorization { CreatedAt = null };

            authorization.CreatedAtDateTime.ShouldBe(default);

            authorization.CreatedAt = 1487889741;
            authorization.CreatedAtDateTime.ShouldBe(CreatedAt);
        }

        [Fact]
        public void TestSimklAuthorizationToString()
        {
            var origin = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime utcNow = DateTime.UtcNow;

            long utcNowSeconds = utcNow.Ticks / TimeSpan.TicksPerSecond;
            long originSeconds = origin.Ticks / TimeSpan.TicksPerSecond;
            long differenceSeconds = utcNowSeconds - originSeconds;

            var authorization = new SimklAuthorization();

            authorization.ToString().ShouldBe("no valid access token (expired)");

            authorization.AccessToken = "accessToken";
            authorization.RefreshToken = "refreshToken";
            authorization.ToString().ShouldBe("valid access token (expired)");

            authorization.CreatedAt = (ulong)differenceSeconds;
            authorization.CreatedAtDateTime.ShouldBe(origin.AddSeconds(differenceSeconds));
            authorization.ExpiresIn = 600;
            authorization.ToString().ShouldBe($"valid access token (valid until {authorization.CreatedAtDateTime.AddSeconds(authorization.ExpiresInSeconds)})");
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithAccessToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithAccessTokenRefreshToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(ACCESS_TOKEN, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithExpiresInAccessToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(1000, ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(1000U);
            authorization.ExpiresInSeconds.ShouldBe(1000U);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithExpiresInAccessTokenRefreshToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(1000, ACCESS_TOKEN, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(1000U);
            authorization.ExpiresInSeconds.ShouldBe(1000U);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithCreatedAtWithoutKindIsUTC()
        {
            var authorization = SimklAuthorization.CreateWith(new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Unspecified), ACCESS_TOKEN);

            // 2026-12-20T10:00:00Z
            authorization.CreatedAt.ShouldBe(1797760800UL);
            authorization.CreatedAtDateTime.ShouldBe(new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc));
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithCreatedAtBefore1970ThrowsArgumentOutOfRangeException()
        {
            Should.Throw<ArgumentOutOfRangeException>(() => SimklAuthorization.CreateWith(new DateTime(1969, 12, 31, 23, 59, 59, DateTimeKind.Utc), ACCESS_TOKEN))
                .ParamName.ShouldBe("createdAt");

            Should.Throw<ArgumentOutOfRangeException>(() => SimklAuthorization.CreateWith(DateTime.MinValue, 3600, ACCESS_TOKEN));
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithCreatedAtAccessToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(createdAtUtcNow, ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithCreatedAtAccessTokenRefreshToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(createdAtUtcNow, ACCESS_TOKEN, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithCreatedAtExpiresInAccessToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(createdAtUtcNow, 1000, ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(1000U);
            authorization.ExpiresInSeconds.ShouldBe(1000U);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithCreatedAtExpiresInAccessTokenRefreshToken()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(createdAtUtcNow, 1000, ACCESS_TOKEN, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(1000U);
            authorization.ExpiresInSeconds.ShouldBe(1000U);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklAuthorizationCreateWithNullValues()
        {
            DateTime createdAtUtcNow = DateTime.UtcNow;
            ulong createdAtUtcNowTimestamp = CalculateTimestamp(createdAtUtcNow);

            var authorization = SimklAuthorization.CreateWith(null, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldNotBeNull();
            authorization.AccessToken.ShouldBeEmpty();
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAtTimestamp.ShouldBeInRange(createdAtUtcNowTimestamp - 10, createdAtUtcNowTimestamp + 10);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeTrue();
            authorization.IsValid.ShouldBeFalse();
            authorization.IsRefreshPossible.ShouldBeTrue();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAtTimestamp.ShouldBeInRange(createdAtUtcNowTimestamp - 10, createdAtUtcNowTimestamp + 10);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(EXPIRES_IN_SECONDS, null, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldNotBeNull();
            authorization.AccessToken.ShouldBeEmpty();
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAtTimestamp.ShouldBeInRange(createdAtUtcNowTimestamp - 10, createdAtUtcNowTimestamp + 10);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeTrue();
            authorization.IsValid.ShouldBeFalse();
            authorization.IsRefreshPossible.ShouldBeTrue();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(EXPIRES_IN_SECONDS, ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAtTimestamp.ShouldBeInRange(createdAtUtcNowTimestamp - 10, createdAtUtcNowTimestamp + 10);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(createdAtUtcNow, null, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldNotBeNull();
            authorization.AccessToken.ShouldBeEmpty();
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeTrue();
            authorization.IsValid.ShouldBeFalse();
            authorization.IsRefreshPossible.ShouldBeTrue();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(createdAtUtcNow, ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeTrue();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(createdAtUtcNow, EXPIRES_IN_SECONDS, null, REFRESH_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldNotBeNull();
            authorization.AccessToken.ShouldBeEmpty();
            authorization.RefreshToken.ShouldBe(REFRESH_TOKEN);
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeTrue();
            authorization.IsValid.ShouldBeFalse();
            authorization.IsRefreshPossible.ShouldBeTrue();

            // ----------------------------------------------------------------------------------------

            authorization = SimklAuthorization.CreateWith(createdAtUtcNow, EXPIRES_IN_SECONDS, ACCESS_TOKEN);

            authorization.ShouldNotBeNull();
            authorization.AccessToken.ShouldBe(ACCESS_TOKEN);
            authorization.RefreshToken.ShouldNotBeNull();
            authorization.RefreshToken.ShouldBeEmpty();
            authorization.ExpiresIn.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.ExpiresInSeconds.ShouldBe(EXPIRES_IN_SECONDS);
            authorization.CreatedAt.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtTimestamp.ShouldBe(createdAtUtcNowTimestamp);
            authorization.CreatedAtDateTime.ShouldBe(createdAtUtcNow, TimeSpan.FromSeconds(1));
            authorization.Scope.ShouldBe(SimklAccessScope.Read);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.IgnoreExpiration.ShouldBeFalse();
            authorization.IsExpired.ShouldBeFalse();
            authorization.IsValid.ShouldBeTrue();
            authorization.IsRefreshPossible.ShouldBeFalse();
        }

        // A derived record prints the members of the base record with its PrintMembers, which must not show the tokens.
        [Fact]
        public void TestSimklAuthorizationDerivedRecordToStringRedactsTokens()
        {
            var authorization = new DerivedAuthorization
            {
                AccessToken = ACCESS_TOKEN,
                RefreshToken = REFRESH_TOKEN,
                TokenType = SimklAccessTokenType.Bearer,
                Scope = SimklAccessScope.Read,
                CreatedAt = 1797760800,
                ExpiresIn = 600,
                Name = "custom"
            };

            authorization.ToString().ShouldBe($"DerivedAuthorization {{ AccessToken = ***, RefreshToken = ***, TokenType = {SimklAccessTokenType.Bearer}, "
                + $"Scope = {SimklAccessScope.Read}, CreatedAt = 1797760800, ExpiresIn = 600, IgnoreExpiration = False, Name = custom }}");
        }

        private static ulong CalculateTimestamp(DateTime createdAt) => (ulong)new DateTimeOffset(createdAt).ToUnixTimeSeconds();

        private sealed record class DerivedAuthorization : SimklAuthorization
        {
            public string? Name { get; set; }
        }
    }
}
