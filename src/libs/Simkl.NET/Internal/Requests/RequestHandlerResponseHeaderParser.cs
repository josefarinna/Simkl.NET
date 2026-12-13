using System.Net.Http.Headers;

namespace SimklNET
{
    internal static partial class RequestHandler
    {
        private static SimklResponseHeaders ParseSimklResponseHeaders(HttpResponseHeaders responseHeaders)
            => new()
            {
                Page = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_KEY),
                Limit = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_LIMIT_KEY),
                PageCount = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_COUNT_KEY),
                ItemCount = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_ITEM_COUNT_KEY),
                RateLimitLimit = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_RATE_LIMIT_LIMIT),
                RateLimitRemaining = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_RATE_LIMIT_REMAINING),
                RetryAfter = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_RETRY_AFTER)
            };

        private static string? GetHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => responseHeaders.TryGetValues(headerName, out IEnumerable<string>? values) ? values.First() : null;

        private static uint? GetUIntHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => uint.TryParse(GetHeaderValue(responseHeaders, headerName), out uint value) ? value : null;
    }
}
