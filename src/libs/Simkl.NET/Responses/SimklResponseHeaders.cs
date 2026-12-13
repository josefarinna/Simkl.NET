namespace SimklNET
{
    /// <summary>A collection of Simkl headers.</summary>
    public sealed class SimklResponseHeaders : ISimklResponseHeaders, ISimklPagedResponseHeaders
    {
        /// <summary>The Simkl "X-Pagination-Page" header.</summary>
        public uint? Page { get; internal set; }

        /// <summary>The Simkl "X-Pagination-Limit" header.</summary>
        public uint? Limit { get; internal set; }

        /// <summary>The Simkl "X-Pagination-Page-Count" header.</summary>
        public uint? PageCount { get; internal set; }

        /// <summary>The Simkl "X-Pagination-Item-Count" header.</summary>
        public uint? ItemCount { get; internal set; }

        /// <summary>
        /// The Simkl "X-RateLimit-Limit" header: the user's daily allowance.
        /// <para>Only sent for counted AUTH V2 requests, and not on the first request with a new access token.</para>
        /// </summary>
        public uint? RateLimitLimit { get; internal set; }

        /// <summary>
        /// The Simkl "X-RateLimit-Remaining" header: the requests left today for the user.
        /// <para>Only sent for counted AUTH V2 requests, and not on the first request with a new access token.</para>
        /// </summary>
        public uint? RateLimitRemaining { get; internal set; }

        /// <summary>The "Retry-After" header: the seconds until the daily quota resets. Only sent on a daily-quota 429 response.</summary>
        public uint? RetryAfter { get; internal set; }
    }
}
