# Basic Setup

The main entry point to the library is a [`SimklClient`](xref:SimklNET.SimklClient) instance.

## Key Points
- A Client ID is always necessary. You get it when you [register your app](https://simkl.com/settings/developer/) on Simkl.
- Simkl requires every request to identify your app: set [`AppName`](xref:SimklNET.SimklClient.AppName), [`AppVersion`](xref:SimklNET.SimklClient.AppVersion) and [`UserAgent`](xref:SimklNET.SimklClient.UserAgent).
- A Client Secret is optional. Only apps registered as "Server apps & services" have one, and it must never be shipped inside an app that users install.
- All methods of the [Sync module](../references/modules.md#sync) require an OAuth authorization. Read [Authentication and Authorization](../essentials/auth.md) to get one.

## Client ID

```csharp
using SimklNET;

var client = new SimklClient("Your Simkl Client ID")
{
    AppName = "my-app",
    AppVersion = "1.0",
    UserAgent = "my-app/1.0"
};
```

The Client ID, the app name and the app version are sent as the `client_id`, `app-name` and `app-version` query parameters of every request, and the user agent as the `User-Agent` header.

## Client ID and Client Secret

If your app is registered as a server app, you can also provide its Client Secret. It is sent when exchanging, refreshing and revoking tokens.

```csharp
using SimklNET;

var client = new SimklClient("Your Simkl Client ID", "Your Simkl Client Secret");
```

## Client ID and Authorization

To call requests that require OAuth authorization, the client needs an access token. You can [authenticate the user](../essentials/auth.md) or provide an existing access token:

```csharp
using SimklNET;

var client = new SimklClient("Your Simkl Client ID")
{
    Authorization = SimklAuthorization.CreateWith("An existing access token", "An existing refresh token")
};
```

> [!NOTE]
> The XML documentation of every method tells whether it requires OAuth authorization.
