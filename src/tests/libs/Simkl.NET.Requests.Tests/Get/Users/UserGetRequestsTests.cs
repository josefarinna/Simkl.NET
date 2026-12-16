#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Users
{
    public sealed class UserGetRequestsTests
    {
        [Fact]
        public void TestUserSettingsGetRequest()
        {
            var request = new UserSettingsGetRequest();

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("users/settings", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestUserStatsGetRequest()
        {
            var request = new UserStatsGetRequest { UserID = 123456 };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("users/123456/stats", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.User);
            request.ObjectID.ShouldBe("123456");
        }

        [Fact]
        public void TestUserRecentlyWatchedGetRequest()
        {
            var request = new UserRecentlyWatchedGetRequest { UserID = 123456 };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("users/recently-watched-background/123456", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.User);
            request.ObjectID.ShouldBe("123456");
        }

        [Fact]
        public void TestUserGetRequestsValidateThrowsWithZeroID()
        {
            Should.Throw<SimklRequestValidationException>(new UserStatsGetRequest { UserID = 0 }.Validate);
            Should.Throw<SimklRequestValidationException>(new UserRecentlyWatchedGetRequest { UserID = 0 }.Validate);
        }
    }
}
