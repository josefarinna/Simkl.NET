# Async / Await

Every library method that sends a request runs asynchronously and has the suffix `Async`. The common syntax for calling library methods is the following:

```csharp
var result = await client.[ModuleName].[MethodName]Async([arguments]);

// or

var task = client.[ModuleName].[MethodName]Async([arguments]);
var result = await task;

// or, without result

await client.[ModuleName].[MethodName]Async([arguments]);
```

## Cancellation

Every asynchronous method accepts an optional `CancellationToken` as its last parameter:

```csharp
using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));

SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(cancellationTokenSource.Token);
```

This is especially useful for [`PollForAuthorizationAsync`](xref:SimklNET.SimklAuthModule.PollForAuthorizationAsync(System.Threading.CancellationToken)), which keeps polling until the user approves the request or the device expires.

[More information on async programming in C#](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/).
