#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Requests
{
    public sealed class BuildRequestUrlTests
    {
        [Theory]
        [InlineData("redirect", false, "https://api.simkl.com/redirect?client_id=")]
        [InlineData("redirect?simkl=1", false, "https://api.simkl.com/redirect?simkl=1&client_id=")]
        [InlineData("calendar/v2/tv.json", true, "https://data.simkl.in/calendar/v2/tv.json?client_id=")]
        [InlineData(null, false, "https://api.simkl.com/?client_id=")]
        public void TestBuildRequestUrl(string? path, bool isDataRequest, string expectedStart)
        {
            var client = SimklClient.Create(TestConstants.ClientID);

            RequestHandler.BuildRequestUrl(client.Context, new PathRequest(path, isDataRequest)).ShouldStartWith(expectedStart + TestConstants.ClientID);
        }

        private sealed class PathRequest(string? path, bool isDataRequest) : RequestBase(HttpMethod.Get, null)
        {
            internal override SimklOAuthRequirement OAuthRequirement => SimklOAuthRequirement.NotRequired;

            internal override bool IsDataRequest => isDataRequest;

            internal override void BuildUri()
            {
                if (path != null)
                    RequestUri = new Uri(path, UriKind.Relative);
            }
        }
    }
}