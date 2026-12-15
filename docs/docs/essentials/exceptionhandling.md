# Exception Handling

Every exception of the library inherits from [`SimklException`](xref:SimklNET.SimklException). That means you don't need to catch every single exception thrown by the library, only [`SimklException`](xref:SimklNET.SimklException).

## Usage

```csharp
using SimklNET;

try
{
    SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync();
}
catch (SimklApiException ex) // An error returned by the Simkl API
{
    Console.WriteLine($"Exception message: {ex.Message}");
    Console.WriteLine($"Status code: {ex.StatusCode}");
    Console.WriteLine($"Simkl error: {ex.Error} - {ex.ErrorMessage}");
}
catch (SimklException ex) // Base exception type
{
    Console.WriteLine($"Exception message: {ex.Message}");
}
```

If you want to catch a specific exception, the usage looks like this:

```csharp
try
{
    SimklResponse response = await client.Playback.RemoveSessionAsync(playbackID);
}
catch (SimklApiNotFoundException ex) // The playback session does not exist
{
    // Do something with the exception
}
catch (SimklException ex) // Base exception type
{
    // Do something with the exception
}
```

## API Exceptions

Errors returned by the Simkl API are thrown as a [`SimklApiException`](xref:SimklNET.SimklApiException). It contains the request, the status code, the response content, and the `Error` and `ErrorMessage` of the Simkl error response.

For known status codes, a subclass is thrown:

| Exception | Status Code |
|---|---|
| [`SimklApiBadRequestException`](xref:SimklNET.SimklApiBadRequestException) | 400 Bad Request |
| [`SimklApiAuthorizationException`](xref:SimklNET.SimklApiAuthorizationException) | 401 Unauthorized - the access token is missing, invalid or expired |
| [`SimklApiClientIDFailedException`](xref:SimklNET.SimklApiClientIDFailedException) | 412 Precondition Failed - the Client ID is missing, wrong or suspended |
| [`SimklApiForbiddenException`](xref:SimklNET.SimklApiForbiddenException) | 403 Forbidden |
| [`SimklApiNotFoundException`](xref:SimklNET.SimklApiNotFoundException) | 404 Not Found |
| [`SimklApiMethodNotAllowedException`](xref:SimklNET.SimklApiMethodNotAllowedException) | 405 Method Not Allowed |
| [`SimklApiConflictException`](xref:SimklNET.SimklApiConflictException) | 409 Conflict |
| [`SimklApiRateLimitException`](xref:SimklNET.SimklApiRateLimitException) | 429 Too Many Requests |
| [`SimklApiServerException`](xref:SimklNET.SimklApiServerException) | 500 Internal Server Error |
| [`SimklApiBadGatewayException`](xref:SimklNET.SimklApiBadGatewayException) | 502 Bad Gateway |
| [`SimklApiServerUnavailableException`](xref:SimklNET.SimklApiServerUnavailableException) | 503 Service Unavailable |
| [`SimklApiGatewayTimeoutException`](xref:SimklNET.SimklApiGatewayTimeoutException) | 504 Gateway Timeout |
| [`SimklApiCloudflareException`](xref:SimklNET.SimklApiCloudflareException) | Cloudflare errors (520, 521, 522) |

## Authentication Exceptions

Errors of the [authentication](auth.md) requests are thrown as a subclass of [`SimklApiAuthenticationException`](xref:SimklNET.SimklApiAuthenticationException):

- [`SimklApiAuthenticationOAuthException`](xref:SimklNET.SimklApiAuthenticationOAuthException): the authorization code, refresh token or code verifier is not valid, expired or revoked, or the client authentication failed.
- [`SimklApiAuthenticationDeviceException`](xref:SimklNET.SimklApiAuthenticationDeviceException): the device code expired, the user denied the request, or the app is not registered for AUTH V2.

## Rate Limit Exception

A [`SimklApiRateLimitException`](xref:SimklNET.SimklApiRateLimitException) is thrown when the rate limit is exceeded. It provides `RetryAfter`, the number of seconds to wait before retrying, and the `RateLimitLimit` and `RateLimitRemaining` values.

## Argument Exceptions

[`ArgumentNullException`](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception), [`ArgumentException`](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception) and [`ArgumentOutOfRangeException`](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception) are thrown if invalid arguments are passed to library methods, e.g. ratings outside 1 - 10.

> [!NOTE]
> **Simkl.NET** checks all input parameters before any request is sent.

## Request Validation Exception

The parameters of a request are validated before it is sent. If a parameter is not valid, e.g. a playback ID of `0`, a [`SimklRequestValidationException`](xref:SimklNET.SimklRequestValidationException) is thrown.

## Post Validation Exception

For post requests, a [`SimklPostValidationException`](xref:SimklNET.SimklPostValidationException) is thrown if the post object contains invalid data, e.g. a [`SimklSyncHistoryPost`](xref:SimklNET.SimklSyncHistoryPost) without any items.
