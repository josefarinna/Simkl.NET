using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace SimklNET
{
    internal sealed class ExceptionParameters
    {
        internal required HttpRequestMessage Request { get; init; }

        internal required HttpStatusCode StatusCode { get; init; }

        internal required HttpMethod Method { get; init; }

        internal required string ResponseContent { get; init; }

        internal required string ReasonPhrase { get; init; }

        internal required HttpResponseHeaders Headers { get; init; }

        internal required SimklResponseHeaders SimklHeaders { get; init; }

        internal required HttpContentHeaders ContentHeaders { get; init; }

        internal required RequestFlags Flags { get; init; }

        internal required SimklRequestObjectType RequestObjectType { get; init; }

        internal required string ObjectID { get; init; }

        internal required bool IsInAuthorizationPolling { get; init; }

        /// <summary>The parsed Simkl error body, or null if the response content is not a Simkl error body.</summary>
        internal SimklErrorResponse? ErrorResponse { get; init; }

        internal static async Task<ExceptionParameters> CreateAsync(RequestBase request, HttpResponseMessage responseMessage,
                                                                    SimklResponseHeaders simklHeaders, bool isInAuthorizationPolling,
                                                                    CancellationToken cancellationToken = default)
        {
#if NET5_0_OR_GREATER
            string responseContent = await responseMessage.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
            HttpContent content = new StringContent(string.Empty);
            string responseContent = string.Empty;

            if (responseMessage.Content != null)
            {
                content = responseMessage.Content;
                responseContent = await content.ReadAsStringAsync().ConfigureAwait(false);
            }
#endif

            return new()
            {
                Request = request,
                StatusCode = responseMessage.StatusCode,
                Method = request.Method,
                ResponseContent = responseContent,
                ReasonPhrase = responseMessage.ReasonPhrase ?? string.Empty,
                Headers = responseMessage.Headers,
                SimklHeaders = simklHeaders,
#if NET5_0_OR_GREATER
                ContentHeaders = responseMessage.Content.Headers,
#else
                ContentHeaders = responseMessage.Content != null ? responseMessage.Content.Headers : content.Headers,
#endif
                Flags = request.Flags,
                RequestObjectType = request.RequestObjectType,
                ObjectID = request.ObjectID,
                IsInAuthorizationPolling = isInAuthorizationPolling,
                ErrorResponse = await TryReadErrorResponseAsync(responseContent, cancellationToken).ConfigureAwait(false)
            };
        }

        /// <summary>Reads the Simkl error body, returning null if the content is empty or not a valid error body.</summary>
        private static async Task<SimklErrorResponse?> TryReadErrorResponseAsync(string? json, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                using var contentStream = new MemoryStream(Encoding.UTF8.GetBytes(json));
                return await contentStream.ReadAsJsonAsync<SimklErrorResponse>(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                // Invalid content (e.g. an HTML error page or a JSON array) is ignored.
                return null;
            }
        }
    }
}
