using System.Globalization;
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
                RetryAfter = GetRetryAfterSeconds(responseHeaders)
            };

        private static string? GetHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => responseHeaders.TryGetValues(headerName, out IEnumerable<string>? values) ? values.FirstOrDefault() : null;

        private static uint? GetUIntHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => uint.TryParse(GetHeaderValue(responseHeaders, headerName), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint value)
                ? value
                : null;

        /// <summary>
        /// Gets the seconds to wait of the <c>Retry-After</c> header, which is a number of seconds or an HTTP date (the time to wait
        /// until, rounded up to seconds; a date in the past is no time to wait, and one beyond the range of the seconds is the
        /// longest wait).
        /// </summary>
        private static uint? GetRetryAfterSeconds(HttpResponseHeaders responseHeaders)
        {
            TimeSpan? delay = responseHeaders.RetryAfter switch
            {
                { Delta: TimeSpan delta } => delta,
                { Date: DateTimeOffset date } => date - DateTimeOffset.UtcNow,
                _ => null
            };

            return delay is TimeSpan value ? (uint)Math.Min(uint.MaxValue, Math.Ceiling(Math.Max(0, value.TotalSeconds))) : null;
        }
    }
}
