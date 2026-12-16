#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.DeleteRequests.CustomLists
{
    public sealed class CustomListDeleteRequestTests
    {
        [Fact]
        public void TestCustomListDeleteRequest()
        {
            var request = new CustomListDeleteRequest { ListID = 259709 };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("lists/259709", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Delete);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.CustomList);
            request.ObjectID.ShouldBe("259709");
        }

        [Fact]
        public void TestCustomListDeleteRequestValidateThrowsWithZeroID()
            => Should.Throw<SimklRequestValidationException>(new CustomListDeleteRequest { ListID = 0 }.Validate);
    }
}
