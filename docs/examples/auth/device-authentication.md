# Device Flow

In this example we authenticate a user with the [device flow](../../docs/essentials/auth.md#device-flow) to get a Simkl authorization, which is required for OAuth requests.

The client needs the Client ID of your Simkl app. Every request also identifies the app with its name, version and user agent.

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs#CreateClient)]

## Create a new device

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs#GenerateDevice)]

The user needs to visit the verification URI of the device and enter its user code.

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs#ShowUserCode)]

## Poll for Authorization

At the same time, we poll for the authorization. The library waits the interval required by Simkl between requests.

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs#PollForAuthorization)]

There are some additional steps in this example, which are not required for authenticating. They only show the usage in the context of this example.

## Refresh Authorization

Refreshing an existing authorization:

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs#RefreshAuthorization)]

## Revoke Authorization

Revoking an existing authorization:

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs#RevokeAuthorization)]

The complete code of this example:

[!code-csharp[](../../codesnippets/examples/auth/DeviceAuthenticationExample.cs)]
