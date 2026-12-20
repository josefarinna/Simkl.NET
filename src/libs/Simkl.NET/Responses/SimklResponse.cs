#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

using System.Net;
using System.Net.Http.Headers;

namespace SimklNET
{
    /// <summary>A Simkl response with no content.</summary>
    public partial class SimklResponse : ISimklResponseHeaders
    {
        /// <summary>A collection of already parsed Simkl headers from <see cref="Headers" />.</summary>
        public SimklResponseHeaders? SimklHeaders { get; internal set; }

        /// <summary>The headers of the response message.</summary>
        public HttpResponseHeaders? Headers { get; internal set; }

        /// <summary>The status code of the response message.</summary>
        public HttpStatusCode StatusCode { get; internal set; }

        /// <summary>
        /// Gets, whether the request for this response was successful.
        /// <para>A redirect status code is a success for the requests, which read the redirect, like those of <see cref="SimklRedirectModule" />.</para>
        /// </summary>
#if NET6_0_OR_GREATER
        [MemberNotNullWhen(true, nameof(SimklHeaders))]
        [MemberNotNullWhen(true, nameof(Headers))]
#endif
        public bool IsSuccess => ((int)StatusCode >= 200 && (int)StatusCode <= 299) || (IsRedirectExpected && RequestHandler.IsRedirectStatusCode(StatusCode));

        /// <summary>Whether the request reads a redirect, so a redirect status code is a success.</summary>
        internal bool IsRedirectExpected { get; set; }

        /// <summary>The Simkl "X-Pagination-Page" header.</summary>
        public uint? Page => SimklHeaders?.Page;

        /// <summary>The Simkl "X-Pagination-Limit" header.</summary>
        public uint? Limit => SimklHeaders?.Limit;

        /// <summary>
        /// The Simkl "X-RateLimit-Limit" header: the user's daily allowance.
        /// <para>Only sent for counted AUTH V2 requests, and not on the first request with a new access token.</para>
        /// </summary>
        public uint? RateLimitLimit => SimklHeaders?.RateLimitLimit;

        /// <summary>
        /// The Simkl "X-RateLimit-Remaining" header: the requests left today for the user.
        /// <para>Only sent for counted AUTH V2 requests, and not on the first request with a new access token.</para>
        /// </summary>
        public uint? RateLimitRemaining => SimklHeaders?.RateLimitRemaining;

        /// <summary>The "Retry-After" header: the seconds until the daily quota resets. Only sent on a daily-quota 429 response.</summary>
        public uint? RetryAfter => SimklHeaders?.RetryAfter;

        /// <summary>Implicit conversion to bool for this response. A <see langword="null" /> response is <see langword="false" />.</summary>
        /// <param name="response">The <see cref="SimklResponse" /> instance, which will be converted to bool.</param>
        public static implicit operator bool(SimklResponse? response) => response?.IsSuccess == true;
    }

    /// <summary>A Simkl response with content of type <typeparamref name="TResponseContentType" />.</summary>
    /// <typeparam name="TResponseContentType">The content type.</typeparam>
    public partial class SimklResponse<TResponseContentType> : SimklResponse
    {
        /// <summary>Gets, whether this response has a content value set.</summary>
#if NET6_0_OR_GREATER
        [MemberNotNullWhen(true, nameof(Content))]
        [MemberNotNullWhen(true, nameof(ContentHeaders))]
#endif
        public bool HasValue => Content is not null;

        /// <summary>The content of the response.</summary>
        public TResponseContentType? Content { get; internal set; }

        /// <summary>The headers of the response messsage content.</summary>
        public HttpContentHeaders? ContentHeaders { get; internal set; }

        /// <summary>Implicit conversion to bool for this response. A <see langword="null" /> response is <see langword="false" />.</summary>
        /// <param name="response">The <see cref="SimklResponse{TResponseContentType}" /> instance, which will be converted to bool.</param>
        public static implicit operator bool(SimklResponse<TResponseContentType>? response) => response?.IsSuccess == true && response.HasValue;
    }
}
