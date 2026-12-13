using System.Net;
using System.Text;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Exceptions
{
    internal static class ExceptionsTestUtility
    {
        internal const string TestUri = "tests/exceptions/mock";
        internal const string TestResponseContent = "response content";

        internal static Task<ExceptionParameters> CreateMockExceptionParametersAsync(HttpStatusCode statusCode, HttpMethod httpMethod,
            string? objectID = null, string? responseContent = null, SimklResponseHeaders? simklHeaders = null)
        {
            var requestMessage = new MockRequest(httpMethod, new Uri(TestUri, UriKind.Relative), objectID ?? string.Empty);

            var responseMessage = new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(responseContent ?? TestResponseContent, Encoding.UTF8)
            };

            simklHeaders ??= new SimklResponseHeaders();

            return ExceptionParameters.CreateAsync(requestMessage, responseMessage, simklHeaders, false);
        }
    }
}
