# Configuration

The [`SimklClient`](xref:SimklNET.SimklClient) has some settings, which you can configure to your needs.

```csharp
using SimklNET;

var client = new SimklClient("Your Simkl Client ID");
```

## App Identification

Simkl requires every request to identify the app that sends it.

```csharp
// Sent as "app-name" query parameter: a short, lowercase identifier of your app.
client.AppName = "my-app";

// Sent as "app-version" query parameter: the current version of your app.
client.AppVersion = "1.0";

// Sent as "User-Agent" header: a descriptive identifier of your app, ideally "name/version".
client.UserAgent = "my-app/1.0";
```

If they are not set, the client sends `simkl-net` as app name, and the version of the library as app version and in the user agent (`Simkl.NET/<version>`). Set your own values, so Simkl can identify your app.

The user agent can also be passed to the constructor:

```csharp
var client = new SimklClient("Your Simkl Client ID", userAgent: "my-app/1.0");
```

## Redirect URI

The authorization code flow sends the user back to a redirect URI, which must exactly match one of the redirect URIs registered for your app.

```csharp
client.Auth.RedirectUri = "https://example.com/simkl/callback";
```

## Optional Authorization

Some requests accept an optional OAuth authorization. By default, the client sends the access token with them, if it has one.

You can disable this with the following setting:

```csharp
client.IgnoreOAuthIfOptional = true;
```

Requests that require OAuth authorization always send the access token.
