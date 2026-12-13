# Authentication and Authorization

Authentication is necessary to call Simkl API requests that require authorization, like every method of the [Sync module](../references/modules.md#sync). Every method in the library that requires authorization indicates this in its documentation.

**Simkl.NET** supports both flows of [Simkl AUTH V2](https://api.simkl.org/api-reference/auth-v2):

- The [authorization code flow with PKCE](auth.md#authorization-code-flow-with-pkce), for apps that can open a browser and receive a redirect.
- The [device flow](auth.md#device-flow), for TVs, consoles, command line tools and other devices without a browser.

## Authorization

The [`SimklAuthorization`](xref:SimklNET.SimklAuthorization) record class contains the access token and the refresh token of a user. It also tells you when it was created, whether it is expired (`IsExpired`) and whether it can be [refreshed](auth.md#refresh-authorization) (`IsRefreshPossible`).

Simkl access tokens expire after 7 days ([`SimklAuthorization.DefaultExpiresInSeconds`](xref:SimklNET.SimklAuthorization.DefaultExpiresInSeconds)). Simkl does not return when a token was created, so the creation time is the time when the library received it.

If you already have an access token (and optionally a refresh token), you can create a new [`SimklAuthorization`](xref:SimklNET.SimklAuthorization) instance in one of the following ways:

```csharp
using SimklNET;

SimklAuthorization authorization = SimklAuthorization.CreateWith("existing access token");

// or

SimklAuthorization authorization = SimklAuthorization.CreateWith("existing access token", "existing refresh token");

// or, if you also know when the authorization was created and when it expires

DateTime createdAt = DateTime.UtcNow.AddDays(-2);
uint expiresInSeconds = SimklAuthorization.DefaultExpiresInSeconds; // 7 days

SimklAuthorization authorization = SimklAuthorization.CreateWith(createdAt, expiresInSeconds, "existing access token", "existing refresh token");
```

And then pass it to your [`SimklClient`](xref:SimklNET.SimklClient) instance:

```csharp
client.Authorization = authorization;
```

> [!NOTE]
> The methods that create an authorization set it in the client automatically. You only need to store it, for example [serialized as JSON](../utilities/serialization.md), to reuse it later.

## Authorization Code Flow with PKCE

The workflow of the [authorization code flow](https://api.simkl.org/api-reference/oauth2-pkce) is the following:

1. Create a PKCE challenge and an authorization URL. The code verifier of the challenge is stored in [`SimklClient.CodeVerifier`](xref:SimklNET.SimklClient.CodeVerifier).

```csharp
using SimklNET;

client.Auth.RedirectUri = "https://example.com/simkl/callback";

SimklPkceChallenge pkce = SimklPkce.Create();
string authorizationUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(pkce, SimklAccessScope.ReadWrite);
```

2. Open the `authorizationUrl` in a browser. The user signs in and approves your app.
3. Simkl redirects the user to your redirect URI with the `code` and `state` query parameters. Check that `state` equals [`SimklClient.AntiForgeryToken`](xref:SimklNET.SimklClient.AntiForgeryToken).
4. Exchange the code for an authorization:

```csharp
using SimklNET;

client.OAuthAuthorizationCode = code; // the "code" query parameter of the redirect
SimklResponse<SimklAuthorization> authorizationResponse = await client.Auth.GetAuthorizationAsync();
SimklAuthorization authorization = authorizationResponse.Content!;
```

If the code verifier is not stored in the same client instance, for example because the redirect is handled by another process, pass it explicitly:

```csharp
SimklResponse<SimklAuthorization> authorizationResponse = await client.Auth.GetAuthorizationAsync(code, codeVerifier);
```

> [!NOTE]
> Without a scope, Simkl grants [`SimklAccessScope.Read`](xref:SimklNET.SimklAccessScope). Request [`SimklAccessScope.ReadWrite`](xref:SimklNET.SimklAccessScope) to change the user's library.

[Here](../../examples/auth/oauth-authentication.md) is an example of how to authenticate a user with the authorization code flow.

## Device Flow

The workflow of the [device flow](https://api.simkl.org/api-reference/oauth2-device) is the following:

1. Create a new [`SimklDevice`](xref:SimklNET.SimklDevice). It is stored in [`SimklClient.Device`](xref:SimklNET.SimklClient.Device) and is valid for about 15 minutes.

```csharp
using SimklNET;

SimklResponse<SimklDevice> deviceResponse = await client.Auth.GenerateDeviceAsync(SimklAccessScope.ReadWrite);
SimklDevice device = deviceResponse.Content!;
```

2. Show the user the `device.VerificationUri` and the `device.UserCode`. The user opens the URL on another device and enters the code. `device.VerificationUriComplete` already contains the code, for example to show it as QR code.
3. At the same time, poll for the new authorization. The library waits the interval required by Simkl between requests, and throws a [`SimklApiAuthenticationDeviceException`](xref:SimklNET.SimklApiAuthenticationDeviceException) if the device expires or the user denies the request.

```csharp
using SimklNET;

SimklResponse<SimklAuthorization> authorizationResponse = await client.Auth.PollForAuthorizationAsync();
SimklAuthorization authorization = authorizationResponse.Content!;
```

[Here](../../examples/auth/device-authentication.md) is an example of how to authenticate a user with the device flow.

## Refresh Authorization

Refresh the authorization before the access token expires. The [`SimklAuthorization`](xref:SimklNET.SimklAuthorization) needs a valid refresh token, which you can check with `IsRefreshPossible`.

```csharp
using SimklNET;

// Precondition: client.Authorization is already set
SimklResponse<SimklAuthorization> newAuthorizationResponse = await client.Auth.RefreshAuthorizationAsync();
SimklAuthorization newAuthorization = newAuthorizationResponse.Content!;
```

## Revoke Authorization

Revoking the current authorization invalidates its access token and refresh token:

```csharp
await client.Auth.RevokeAuthorizationAsync();
```

You can also revoke a given token:

```csharp
await client.Auth.RevokeAuthorizationAsync("a refresh token", SimklTokenTypeHint.RefreshToken);
```
