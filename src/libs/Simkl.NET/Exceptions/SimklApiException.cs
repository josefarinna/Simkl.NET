using System.Net;
using System.Net.Http.Headers;

namespace SimklNET
{
    /// <summary>
    /// Base class for all Simkl.NET API exceptions.
    /// <para>
    /// Contains the status code, the reason phrase, the headers and the content of the response, the error of its Simkl error body,
    /// and the URI and method of the request. The request body is not kept, as it can hold secrets (see <see cref="RequestUri" />).
    /// </para>
    /// </summary>
    public partial class SimklApiException : SimklException
    {
        /// <summary>Response HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>The server's reason phrase.</summary>
        public string ReasonPhrase { get; }

        /// <summary>Request HTTP method.</summary>
        public HttpMethod HttpMethod { get; }

        /// <summary><see cref="Uri"/> used to send the request.</summary>
        /// <remarks>
        /// The request message itself is not kept: its headers and content hold the access token, the client secret and the
        /// refresh token, which would be exposed by the exception (e.g. in logs that serialize its properties).
        /// </remarks>
        public Uri RequestUri { get; }

        /// <summary>HTTP response content as string.</summary>
        public string ResponseContent { get; }
        /// <summary>
        /// The machine-readable error identifier from the response body (the <c>error</c> field), e.g. <c>user_token_failed</c>,
        /// <c>invalid_token</c> or <c>invalid_grant</c>. Null if the response has no Simkl error body.
        /// <para>Simkl recommends branching on this value, never on <see cref="ErrorMessage" />.</para>
        /// </summary>
        public string? Error { get; }

        /// <summary>
        /// The human-readable error guidance from the response body (the <c>message</c> field, or <c>error_description</c>
        /// for the OAuth endpoints). Null if the response has none. It may be reworded at any time, so use it only for display and logging.
        /// </summary>
        public string? ErrorMessage { get; }

        /// <summary>HTTP response headers.</summary>
        public HttpResponseHeaders Headers { get; }

        /// <summary>HTTP response content headers.</summary>
        public HttpContentHeaders ContentHeaders { get; }
    }
}
