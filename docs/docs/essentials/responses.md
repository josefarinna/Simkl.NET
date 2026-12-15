# Responses

**Simkl.NET** has three response types.

## Response Types

- [`SimklResponse`](xref:SimklNET.SimklResponse) for Simkl responses without content, e.g. [`RemoveSessionAsync`](xref:SimklNET.SimklPlaybackModule.RemoveSessionAsync(System.UInt32,System.Threading.CancellationToken))
- [`SimklResponse<TContentType>`](xref:SimklNET.SimklResponse`1) for Simkl responses that return a single object, where `TContentType` is the type of that object
- [`SimklListResponse<TContentType>`](xref:SimklNET.SimklListResponse`1) for Simkl responses that return a list of objects, where `TContentType` is the type of a list item. It can be enumerated and indexed directly.

## Response Properties

- `bool IsSuccess`: Indicates whether the request succeeded.
- `HttpStatusCode StatusCode`: The HTTP status code of the response.
- `HttpResponseHeaders? Headers`: The HTTP headers of the response.

[`SimklResponse<TContentType>`](xref:SimklNET.SimklResponse`1) and [`SimklListResponse<TContentType>`](xref:SimklNET.SimklListResponse`1) also have:

- `bool HasValue`: Indicates whether the response contains content.
- `TContentType? Content` / `IReadOnlyList<TContentType>? Content`: The content of the response.

## Rate Limit Headers

Every response exposes the rate limit headers returned by the Simkl API:

- `uint? RateLimitLimit`: The number of requests allowed in the current window.
- `uint? RateLimitRemaining`: The number of requests left in the current window.
- `uint? RetryAfter`: The number of seconds to wait before retrying, if the rate limit was exceeded.

## Exceptions

The library throws a [`SimklException`](xref:SimklNET.SimklException) (or a subclass, such as [`SimklApiNotFoundException`](xref:SimklNET.SimklApiNotFoundException) or [`SimklApiRateLimitException`](xref:SimklNET.SimklApiRateLimitException)) when a request fails or returns an HTTP error status code. Read [Exception Handling](exceptionhandling.md) for more information.

## Example Usage

```csharp
using SimklNET;

try
{
    SimklListResponse<SimklPlaybackSession> playbackResponse = await client.Playback.GetSessionsAsync(SimklPlaybackItemType.Movie);

    if (playbackResponse.IsSuccess && playbackResponse.HasValue)
    {
        Console.WriteLine($"Paused movies: {playbackResponse.Count}");
        Console.WriteLine($"Remaining requests: {playbackResponse.RateLimitRemaining}");

        foreach (SimklPlaybackSession session in playbackResponse)
        {
            Console.WriteLine($"{session.Movie?.Title}: {session.Progress}% (paused at {session.PausedAt})");
        }
    }
}
catch (SimklException ex)
{
    Console.WriteLine($"Simkl API Error: {ex.Message}");
}
```
