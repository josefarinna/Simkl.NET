using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Requests
{
    // A request is only sent once, so the request handler disposes it (with its content) when it is done with it.
    public sealed class RequestDisposalTests
    {
        private const string RequestUri = "sync/activities";

        [Fact]
        public async Task TestRequestIsDisposedAfterResponse()
        {
            SimklClient client = ModuleTestUtility.GetClient(RequestUri, HttpStatusCode.NoContent);
            var request = new TrackingRequest();

            SimklResponse response = await RequestHandler.ExecuteNoContentRequestAsync(client.Context, request, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            request.IsDisposed.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRequestIsDisposedAfterApiException()
        {
            SimklClient client = ModuleTestUtility.GetClient(RequestUri, HttpStatusCode.NotFound);
            var request = new TrackingRequest();

            Func<Task<SimklResponse>> act = () => RequestHandler.ExecuteNoContentRequestAsync(client.Context, request, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklApiNotFoundException>();

            request.IsDisposed.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRequestIsDisposedAfterValidationException()
        {
            SimklClient client = ModuleTestUtility.GetClient(RequestUri, HttpStatusCode.NoContent);
            var request = new TrackingRequest(isValid: false);

            Func<Task<SimklResponse>> act = () => RequestHandler.ExecuteNoContentRequestAsync(client.Context, request, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            request.IsDisposed.ShouldBeTrue();
        }

        [Fact]
        public void TestRequestIsDisposedAfterBuildRequestUrl()
        {
            var client = SimklClient.Create(TestConstants.ClientID);
            var request = new TrackingRequest();

            RequestHandler.BuildRequestUrl(client.Context, request).ShouldStartWith(Constants.Api.BaseURL + RequestUri + "?");
            request.IsDisposed.ShouldBeTrue();
        }

        private sealed class TrackingRequest(bool isValid = true) : RequestBase(HttpMethod.Get, null)
        {
            internal bool IsDisposed { get; private set; }

            internal override SimklOAuthRequirement OAuthRequirement => SimklOAuthRequirement.NotRequired;

            internal override void BuildUri() => RequestUri = new Uri(RequestDisposalTests.RequestUri, UriKind.Relative);

            internal override void Validate()
            {
                if (!isValid)
                    throw new SimklRequestValidationException("value", "value is invalid");
            }

            protected override void Dispose(bool disposing)
            {
                IsDisposed = true;
                base.Dispose(disposing);
            }
        }
    }
}