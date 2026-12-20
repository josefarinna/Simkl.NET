using System.Net;

namespace SimklNET
{
    public partial class SimklApiException
    {
        internal static SimklApiException Create(ExceptionParameters parameters, Exception? innerException = null)
            => parameters.StatusCode switch
            {
                Constants.StatusCodes.BadRequest => new SimklApiBadRequestException(parameters, innerException),
                Constants.StatusCodes.Unauthorized => new SimklApiAuthorizationException(parameters, innerException),
                Constants.StatusCodes.Forbidden => new SimklApiForbiddenException(parameters, innerException),
                Constants.StatusCodes.NotFound => new SimklApiNotFoundException(parameters, innerException),
                Constants.StatusCodes.MethodNotAllowed => new SimklApiMethodNotAllowedException(parameters, innerException),
                Constants.StatusCodes.Conflict => new SimklApiConflictException(parameters, innerException),
                Constants.StatusCodes.ClientIDFailed => new SimklApiClientIDFailedException(parameters, innerException),
                Constants.StatusCodes.RateLimitExceeded => new SimklApiRateLimitException(parameters, innerException),
                Constants.StatusCodes.ServerError => new SimklApiServerException(parameters, innerException),
                Constants.StatusCodes.ServiceUnavailableBadGateway => new SimklApiBadGatewayException(parameters, innerException),
                Constants.StatusCodes.ServiceUnavailable => new SimklApiServerUnavailableException(parameters, innerException),
                Constants.StatusCodes.ServiceUnavailableGatewayTimeout => new SimklApiGatewayTimeoutException(parameters, innerException),
                Constants.StatusCodes.ServiceUnavailableCloudflareError520 => new SimklApiCloudflareException(parameters, innerException),
                Constants.StatusCodes.ServiceUnavailableCloudflareError521 => new SimklApiCloudflareException(parameters, innerException),
                Constants.StatusCodes.ServiceUnavailableCloudflareError522 => new SimklApiCloudflareException(parameters, innerException),
                _ => new SimklApiException(parameters, innerException),
            };

        internal SimklApiException(ExceptionParameters parameters, Exception? innerException = null)
            : this(CreateReasonPhrase(parameters.StatusCode), parameters, innerException)
        {
        }

        internal SimklApiException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(CreateExceptionMessage(exceptionMessage, parameters.ErrorResponse), innerException)
        {
            StatusCode = parameters.StatusCode;
            ReasonPhrase = parameters.ReasonPhrase;
            HttpMethod = parameters.Method;
            RequestUri = parameters.Request.RequestUri!;
            ResponseContent = parameters.ResponseContent;
            Headers = parameters.Headers;
            ContentHeaders = parameters.ContentHeaders;
            Error = parameters.ErrorResponse?.Error;
            ErrorMessage = parameters.ErrorResponse?.Message ?? parameters.ErrorResponse?.ErrorDescription;
        }

        private protected static string CreateExceptionMessage(string message) => $"Simkl API request failed. {message}";

        private static string CreateExceptionMessage(string message, SimklErrorResponse? errorResponse)
        {
            string exceptionMessage = CreateExceptionMessage(message);

            if (errorResponse?.Error is string error && error.Length > 0)
            {
                exceptionMessage += $" - Error: {error}";

                if ((errorResponse.Message ?? errorResponse.ErrorDescription) is string errorMessage && errorMessage.Length > 0)
                    exceptionMessage += $" ({errorMessage})";
            }

            return exceptionMessage;
        }

        private protected static string CreateReasonPhrase(HttpStatusCode httpStatusCode)
            => httpStatusCode switch
            {
                Constants.StatusCodes.BadRequest => "Bad Request - the request was malformed",
                Constants.StatusCodes.Unauthorized => "Unauthorized - missing or invalid user access token",
                Constants.StatusCodes.Forbidden => "Forbidden - the request was understood, but the caller is not permitted to perform it",
                Constants.StatusCodes.NotFound => "Not Found - the URL or resource doesn't exist",
                Constants.StatusCodes.MethodNotAllowed => "Method Not Allowed - the path exists, but not with that HTTP method",
                Constants.StatusCodes.Conflict => "Conflict - the resource state conflicts with the request",
                Constants.StatusCodes.ClientIDFailed => "Client ID Failed - the client ID is missing, wrong or suspended, or a throttling block is still active",
                Constants.StatusCodes.RateLimitExceeded => "Rate Limit Exceeded",
                Constants.StatusCodes.ServerError => "Server Error - retry with exponential backoff",
                Constants.StatusCodes.ServiceUnavailableBadGateway => "Bad Gateway - Simkl is being upgraded or briefly unreachable",
                Constants.StatusCodes.ServiceUnavailable => "Service Unavailable - servers are up, but overloaded",
                Constants.StatusCodes.ServiceUnavailableGatewayTimeout => "Service Unavailable - Gateway Timeout",
                Constants.StatusCodes.ServiceUnavailableCloudflareError520 => "Service Unavailable - Cloudflare error - Status Code 520",
                Constants.StatusCodes.ServiceUnavailableCloudflareError521 => "Service Unavailable - Cloudflare error - Status Code 521",
                Constants.StatusCodes.ServiceUnavailableCloudflareError522 => "Service Unavailable - Cloudflare error - Status Code 522",
                _ => $"Response status code does not indicate success: {(int)httpStatusCode}"
            };
    }
}
