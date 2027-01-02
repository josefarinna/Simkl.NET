using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

#if NET6_0_OR_GREATER
using System.Text.Json.Serialization.Metadata;
#endif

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
            HttpContentHeaders contentHeaders = responseMessage.Content.Headers;
#else
            string responseContent = string.Empty;
            HttpContentHeaders contentHeaders;

            if (responseMessage.Content != null)
            {
                responseContent = await responseMessage.Content.ReadAsStringAsync().ConfigureAwait(false);
                contentHeaders = responseMessage.Content.Headers;
            }
            else
            {
                // A response without content has none on .NET Framework: the headers of a new empty content are used, without
                // a Content-Type. It is not disposed, as .NET Framework computes the Content-Length through it (it holds no
                // resources), and it is not shared, as the headers of the exception can be changed.
                contentHeaders = new ByteArrayContent([]).Headers;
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
                ContentHeaders = contentHeaders,
                Flags = request.Flags,
                RequestObjectType = request.RequestObjectType,
                ObjectID = request.ObjectID,
                IsInAuthorizationPolling = isInAuthorizationPolling,
                ErrorResponse = TryReadErrorResponse(responseContent)
            };
        }

        /// <summary>Reads the Simkl error body, returning null if the content is empty or not a valid error body.</summary>
        private static SimklErrorResponse? TryReadErrorResponse(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
#if NET6_0_OR_GREATER
                JsonTypeInfo<SimklErrorResponse> typeInfo = JsonPayloadContent.GetTypeInfo<SimklErrorResponse>(
                    JsonSerializerContextFactory.GetContext<SimklErrorResponse>());

                return JsonSerializer.Deserialize(json, typeInfo);
#else
                // .NET Standard 2.0 has no nullable annotations, so the compiler doesn't know that it is not null here.
                return JsonSerializer.Deserialize<SimklErrorResponse>(json!, Constants.Json.JsonOptions);
#endif
            }
            catch (Exception exception) when (exception is JsonException or NotSupportedException or InvalidOperationException or FormatException)
            {
                // Invalid content (e.g. an HTML error page or a JSON array) is ignored: the exception of the status code is thrown anyway.
                return null;
            }
        }
    }
}
