# Authorization Code Flow

In this example we authenticate a user with the [authorization code flow with PKCE](../../docs/essentials/auth.md#authorization-code-flow-with-pkce) to get a Simkl authorization, which is required for OAuth requests.

The client needs the Client ID of your Simkl app and a redirect URI registered for it. Every request also identifies the app with its name, version and user agent.

[!code-csharp[](../../codesnippets/examples/auth/OAuthAuthenticationExample.cs#CreateClient)]

## Create Authorization URL

Create a PKCE challenge and an authorization URL. The default state is the client's anti-forgery token, and the code verifier is stored in the client.

[!code-csharp[](../../codesnippets/examples/auth/OAuthAuthenticationExample.cs#CreateAuthorizationUrl)]

## Get Authorization

After the user approves the app, Simkl redirects to the redirect URI with the `code` and `state` query parameters. We check the state and exchange the code for an authorization.

[!code-csharp[](../../codesnippets/examples/auth/OAuthAuthenticationExample.cs#GetAuthorization)]

There are some additional steps in this example, which are not required for authenticating. They only show the usage in the context of this example.

## Refresh Authorization

Refreshing an existing authorization:

[!code-csharp[](../../codesnippets/examples/auth/OAuthAuthenticationExample.cs#RefreshAuthorization)]

## Revoke Authorization

Revoking an existing authorization:

[!code-csharp[](../../codesnippets/examples/auth/OAuthAuthenticationExample.cs#RevokeAuthorization)]

The complete code of this example:

[!code-csharp[](../../codesnippets/examples/auth/OAuthAuthenticationExample.cs)]
