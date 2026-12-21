# Dependency Injection

The **Simkl.NET.HttpClientFactory** package registers [`SimklClient`](xref:SimklNET.SimklClient) in a dependency injection container, using [`IHttpClientFactory`](https://learn.microsoft.com/dotnet/core/extensions/httpclient-factory) to manage its HTTP connections.

```bash
dotnet add package Simkl.NET.HttpClientFactory
```

## Registration

Register the client with its settings:

```csharp
using SimklNET;

builder.Services.AddSimklClient("Your Simkl Client ID", appName: "my-app", appVersion: "1.0", userAgent: "my-app/1.0");
```

Or read the settings from the configuration:

```csharp
using SimklNET;

builder.Services.AddSimklClient(builder.Configuration);
```

```json
{
  "SimklNET": {
    "ClientID": "Your Simkl Client ID",
    "ClientSecret": "Your Simkl Client Secret (optional)",
    "AppName": "my-app",
    "AppVersion": "1.0",
    "UserAgent": "my-app/1.0"
  }
}
```

`AddSimklClient` returns the `IHttpClientBuilder` of the HTTP client, named `SimklNET` (`HttpClientFactoryExtensions.HttpClientName`), which you can use to configure it further, e.g. with a timeout or resilience handlers:

```csharp
using SimklNET;

builder.Services.AddSimklClient(builder.Configuration)
    .ConfigureHttpClient(httpClient => httpClient.Timeout = TimeSpan.FromSeconds(30))
    .AddStandardResilienceHandler();
```

The redirect requests of `SimklClient.Redirect` use a second client, `SimklNET.NonRedirecting` (`HttpClientFactoryExtensions.NonRedirectingHttpClientName`), which takes this configuration too, but keeps its own primary handler, as it must not follow redirects. Its options are copied from `SimklNET` after all configurations, so configure `SimklNET` (with the returned builder, `services.AddHttpClient(HttpClientFactoryExtensions.HttpClientName)` or `ConfigureHttpClientDefaults`): what is configured for `SimklNET.NonRedirecting` itself is discarded.

`AddSimklClient` validates the settings when it is called: without a client ID (or with an invalid user agent) it throws an `ArgumentException`.

## Usage

The client is registered as transient service. Each injected [`SimklClient`](xref:SimklNET.SimklClient) is a new instance, so set the authorization of the current user on it:

```csharp
using SimklNET;

public sealed class LibraryService(SimklClient client)
{
    public async Task<SimklSyncActivities?> GetActivitiesAsync(SimklAuthorization authorization, CancellationToken cancellationToken)
    {
        client.Authorization = authorization;

        SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(cancellationToken);
        return response.Content;
    }
}
```
