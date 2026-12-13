namespace SimklNET
{
    /// <summary>
    /// The error body of a failed Simkl request.
    /// <para>
    /// Most endpoints return <c>{error, code, message}</c>; the <c>/oauth2/*</c> endpoints return the RFC 6749 shape
    /// <c>{error, error_description}</c>.
    /// </para>
    /// </summary>
    public record class SimklErrorResponse
    {
        /// <summary>The machine-readable error identifier, e.g. <c>user_token_failed</c>.</summary>
        public string? Error { get; set; }

        /// <summary>The HTTP status code, repeated in the body.</summary>
        public int? Code { get; set; }

        /// <summary>The human-readable error guidance.</summary>
        public string? Message { get; set; }

        /// <summary>The human-readable error guidance of the OAuth endpoints.</summary>
        public string? ErrorDescription { get; set; }
    }
}
