using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Requests
{
    // A successful response without content (which is null on .NET Framework) has no content instead of an error.
    public sealed class NoContentResponseTests
    {
        private const string RequestUri = "sync/activities";

        private static SimklContext Context
            => ModuleTestUtility.GetClient(RequestUri, _ => new HttpResponseMessage(HttpStatusCode.NoContent)).Context;

        [Fact]
        public async Task TestExecuteSingleItemRequestWithoutContent()
            => ShouldHaveNoContent(await RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncActivities>(Context, new ActivitiesRequest(), TestContext.Current.CancellationToken));

        [Fact]
        public async Task TestExecuteOptionalItemRequestWithoutContent()
            => ShouldHaveNoContent(await RequestHandler.ExecuteOptionalItemRequestAsync<SimklSyncActivities>(Context, new ActivitiesRequest(), TestContext.Current.CancellationToken));

        [Fact]
        public async Task TestExecuteListRequestWithoutContent()
            => ShouldHaveNoContent(await RequestHandler.ExecuteListRequestAsync<SimklPlaybackSession>(Context, new ActivitiesRequest(), TestContext.Current.CancellationToken));

        [Fact]
        public async Task TestExecuteItemsRequestWithoutContent()
            => ShouldHaveNoContent(await RequestHandler.ExecuteItemsRequestAsync<SimklPlaybackSession>(Context, new ActivitiesRequest(), TestContext.Current.CancellationToken));

        [Fact]
        public async Task TestExecutePagedListRequestWithoutContent()
            => ShouldHaveNoContent(await RequestHandler.ExecutePagedListRequestAsync<SimklPlaybackSession>(Context, new ActivitiesRequest(), null, TestContext.Current.CancellationToken));

        private static void ShouldHaveNoContent<T>(SimklResponse<T> response) where T : class
        {
            response.IsSuccess.ShouldBeTrue();
            response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            response.Content.ShouldBeNull();
        }

        private sealed class ActivitiesRequest() : RequestBase(HttpMethod.Get, null)
        {
            internal override SimklOAuthRequirement OAuthRequirement => SimklOAuthRequirement.NotRequired;

            internal override void BuildUri() => RequestUri = new Uri(NoContentResponseTests.RequestUri, UriKind.Relative);
        }
    }
}