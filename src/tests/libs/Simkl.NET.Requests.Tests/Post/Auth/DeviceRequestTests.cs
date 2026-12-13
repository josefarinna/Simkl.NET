#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Auth
{
    public sealed class DeviceRequestTests
    {
        private const string URIPath = "oauth2/device";

        [Fact]
        public void TestDeviceRequestHasValidURIPath()
        {
            var deviceRequest = new DeviceRequest
            {
                SimklDevicePost = new SimklDevicePost()
            };

            deviceRequest.BuildUri();
            deviceRequest.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestDeviceRequestHasValidOAuthRequirement()
        {
            var deviceRequest = new DeviceRequest { SimklDevicePost = default! };
            deviceRequest.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
        }

        [Fact]
        public void TestDeviceRequestIsPostRequest()
        {
            var deviceRequest = new DeviceRequest { SimklDevicePost = default! };
            deviceRequest.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestDeviceRequestHasCorrectRequestObjectType()
        {
            var deviceRequest = new DeviceRequest { SimklDevicePost = default! };
            deviceRequest.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestDeviceRequestValidate()
        {
            var deviceRequest = new DeviceRequest { SimklDevicePost = default! };
            Action act = () => deviceRequest.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}

