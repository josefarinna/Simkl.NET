using System.Collections;
using System.Net;

namespace SimklNET.Responses
{
    public sealed class SimklResponseTests
    {
        [Fact]
        public void TestSimklResponseHeaderPropertiesWithoutHeaders()
        {
            var response = SimklResponse.Create(HttpStatusCode.OK, null, null);

            response.Page.ShouldBeNull();
            response.Limit.ShouldBeNull();
            response.RateLimitLimit.ShouldBeNull();
            response.RateLimitRemaining.ShouldBeNull();
            response.RetryAfter.ShouldBeNull();
        }

        [Fact]
        public void TestSimklResponseHeaderPropertiesWithHeaders()
        {
            var response = SimklResponse.Create(HttpStatusCode.OK, CreateHeaders(), null);

            response.Page.ShouldBe(2U);
            response.Limit.ShouldBe(10U);
            response.RateLimitLimit.ShouldBe(1000U);
            response.RateLimitRemaining.ShouldBe(998U);
            response.RetryAfter.ShouldBe(30U);
        }

        [Theory]
        [InlineData(HttpStatusCode.Continue, false)]
        [InlineData(HttpStatusCode.OK, true)]
        [InlineData(HttpStatusCode.NoContent, true)]
        [InlineData(HttpStatusCode.NotFound, false)]
        public void TestSimklResponseImplicitBoolConversion(HttpStatusCode statusCode, bool expected)
        {
            bool result = SimklResponse.Create(statusCode, null, null);
            result.ShouldBe(expected);
        }

        [Theory]
        [InlineData(HttpStatusCode.OK, "content", true)]
        [InlineData(HttpStatusCode.OK, null, false)]
        [InlineData(HttpStatusCode.NotFound, "content", false)]
        public void TestSimklResponseWithContentImplicitBoolConversion(HttpStatusCode statusCode, string? content, bool expected)
        {
            bool result = SimklResponse<string>.Create(statusCode, content, null, null, null);
            result.ShouldBe(expected);
        }

        [Fact]
        public void TestSimklListResponseWithContent()
        {
            var response = SimklListResponse<string>.Create(HttpStatusCode.OK, ["first", "second"], null, null, null);

            response.Count.ShouldBe(2);
            response[0].ShouldBe("first");
            response[1].ShouldBe("second");

            var items = new List<string>();

            foreach (string item in response)
                items.Add(item);

            items.ShouldBe(["first", "second"]);

            IEnumerator enumerator = ((IEnumerable)response).GetEnumerator();
            enumerator.MoveNext().ShouldBeTrue();
            enumerator.Current.ShouldBe("first");

            bool result = response;
            result.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklListResponseWithoutContent()
        {
            var response = SimklListResponse<string>.Create(HttpStatusCode.OK, null, null, null, null);

            response.Count.ShouldBe(0);
            Should.Throw<InvalidOperationException>(() => response[0]);
            Should.Throw<InvalidOperationException>(() => response.GetEnumerator());

            bool result = response;
            result.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklListResponseNotSuccessfulImplicitBoolConversion()
        {
            bool result = SimklListResponse<string>.Create(HttpStatusCode.NotFound, ["item"], null, null, null);
            result.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklPagedResponseWithoutPagingHeaders()
        {
            var response = SimklPagedResponse<string>.Create(HttpStatusCode.OK, ["item"], null, null, null);

            response.PageCount.ShouldBeNull();
            response.ItemCount.ShouldBeNull();
            response.HasPreviousPage.ShouldBeFalse();
            response.HasNextPage.ShouldBeFalse();

            response = SimklPagedResponse<string>.Create(HttpStatusCode.OK, ["item"], new SimklResponseHeaders { Page = 2 }, null, null);

            response.HasPreviousPage.ShouldBeFalse();
            response.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklPagedResponseNotSuccessfulImplicitBoolConversion()
        {
            bool result = SimklPagedResponse<string>.Create(HttpStatusCode.NotFound, ["item"], null, null, null);
            result.ShouldBeFalse();
        }
        [Fact]
        public void TestSimklPagedResponseHeaderProperties()
        {
            SimklPagedResponse<string> response = CreatePagedResponse(page: 2, pageCount: 3);

            response.PageCount.ShouldBe(3U);
            response.ItemCount.ShouldBe(30U);
            response.HasPreviousPage.ShouldBeTrue();
            response.HasNextPage.ShouldBeTrue();

            bool result = response;
            result.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklPagedResponseWithoutResultsHasNoPreviousPage()
        {
            SimklPagedResponse<string> response = CreatePagedResponse(page: 3, pageCount: 0);

            response.HasPreviousPage.ShouldBeFalse();
            response.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public void TestNullResponsesImplicitBoolConversion()
        {
            bool result = (SimklResponse?)null;
            result.ShouldBeFalse();

            result = (SimklResponse<string>?)null;
            result.ShouldBeFalse();

            result = (SimklListResponse<string>?)null;
            result.ShouldBeFalse();

            result = (SimklPagedResponse<string>?)null;
            result.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklPagedResponseWithoutContentImplicitBoolConversion()
        {
            var response = SimklPagedResponse<string>.Create(HttpStatusCode.OK, null, null, null, null);

            bool result = response;
            result.ShouldBeFalse();
        }

        [Fact]
        public async Task TestSimklPagedResponseReturnsItselfIfThereIsNoOtherPage()
        {
            SimklPagedResponse<string> response = CreatePagedResponse(page: 1, pageCount: 1);

            response.HasPreviousPage.ShouldBeFalse();
            response.HasNextPage.ShouldBeFalse();

            (await response.GetPreviousPageAsync(TestContext.Current.CancellationToken)).ShouldBeSameAs(response);
            (await response.GetNextPageAsync(TestContext.Current.CancellationToken)).ShouldBeSameAs(response);
        }

        [Fact]
        public async Task TestSimklPagedResponseThrowsWithoutRequestContext()
        {
            SimklPagedResponse<string> response = CreatePagedResponse(page: 2, pageCount: 3);

            await Should.ThrowAsync<InvalidOperationException>(() => response.GetPreviousPageAsync(TestContext.Current.CancellationToken));
            await Should.ThrowAsync<InvalidOperationException>(() => response.GetNextPageAsync(TestContext.Current.CancellationToken));
        }

        private static SimklPagedResponse<string> CreatePagedResponse(uint page, uint pageCount)
        {
            var headers = new SimklResponseHeaders
            {
                Page = page,
                PageCount = pageCount,
                Limit = 10,
                ItemCount = 30
            };

            return SimklPagedResponse<string>.Create(HttpStatusCode.OK, ["item"], headers, null, null);
        }

        private static SimklResponseHeaders CreateHeaders()
            => new()
            {
                Page = 2,
                Limit = 10,
                RateLimitLimit = 1000,
                RateLimitRemaining = 998,
                RetryAfter = 30
            };
    }
}
