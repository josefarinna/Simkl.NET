#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Search
{
    public sealed class SearchFilePostRequestTests
    {
        [Fact]
        public void TestSearchFilePostRequestHasValidURIPath()
        {
            var request = new SearchFilePostRequest { SimklSearchFilePost = new SimklSearchFilePost { File = "Inception.2010.mkv" } };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("search/file", UriKind.Relative));
        }

        [Fact]
        public void TestSearchFilePostRequestIsPostRequestWithOAuth()
        {
            var request = new SearchFilePostRequest { SimklSearchFilePost = new SimklSearchFilePost { File = "Inception.2010.mkv" } };

            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSearchFilePostRequestValidateThrows()
        {
            Should.Throw<SimklRequestValidationException>(new SearchFilePostRequest { SimklSearchFilePost = null! }.Validate);
            Should.Throw<SimklPostValidationException>(new SearchFilePostRequest { SimklSearchFilePost = new SimklSearchFilePost() }.Validate);
        }
    }
}
