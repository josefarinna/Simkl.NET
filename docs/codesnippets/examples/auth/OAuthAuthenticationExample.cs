using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Authentication;

internal static class AuthenticationOAuthExample
{
    internal static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Authorization Code Flow Example");
        Console.WriteLine();

        #region CreateClient
        Console.WriteLine("Please enter your Simkl Client ID:");
        string? clientID = Console.ReadLine();

        Console.WriteLine("Please enter a redirect URI registered for your Simkl app:");
        string? redirectUri = Console.ReadLine();

        var client = new SimklClient(clientID!)
        {
            AppName = "simkl-net-examples",
            AppVersion = "1.0",
            UserAgent = "simkl-net-examples/1.0"
        };

        client.Auth.RedirectUri = redirectUri!;
        #endregion

        try
        {
            #region CreateAuthorizationUrl
            SimklPkceChallenge pkce = SimklPkce.Create();
            string authorizationUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(pkce, SimklAccessScope.ReadWrite);
            #endregion

            Console.WriteLine("You have to authenticate this application.");
            Console.WriteLine("Please visit the following webpage and approve the application:");
            Console.WriteLine($"{authorizationUrl}\n");

            #region GetAuthorization
            Console.WriteLine("Enter the URL you were redirected to:");
            string? redirectedUrl = Console.ReadLine();

            Dictionary<string, string> query = ParseQuery(redirectedUrl);

            // The state protects against CSRF: it must be the one sent in the authorization URL.
            if (!query.TryGetValue("state", out string? state) || state != client.AntiForgeryToken
                || !query.TryGetValue("code", out string? code))
            {
                Console.WriteLine("-------------- Authentication failed --------------");
                return;
            }

            client.OAuthAuthorizationCode = code;

            SimklResponse<SimklAuthorization> authorizationResponse = await client.Auth.GetAuthorizationAsync();
            SimklAuthorization authorization = authorizationResponse.Content!;

            Console.WriteLine("-------------- Authentication successful --------------");
            authorization.WriteAuthorizationInformation();
            Console.WriteLine("-------------------------------------------------------");
            #endregion

            #region RefreshAuthorization
            Console.WriteLine("Do you want to refresh the current authorization? [y/n]:");
            string? yesNo = Console.ReadLine();

            if (yesNo != null && yesNo.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                SimklResponse<SimklAuthorization> newAuthorizationResponse = await client.Auth.RefreshAuthorizationAsync();
                SimklAuthorization newAuthorization = newAuthorizationResponse.Content!;

                Console.WriteLine("-------------- Authorization refreshed successfully --------------");
                newAuthorization.WriteAuthorizationInformation();
                Console.WriteLine("-------------------------------------------------------");
            }
            #endregion

            #region RevokeAuthorization
            Console.WriteLine("Do you want to revoke your authorization? [y/n]:");
            yesNo = Console.ReadLine();

            if (yesNo != null && yesNo.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                await client.Auth.RevokeAuthorizationAsync();

                Console.WriteLine("-----------------------------------");
                Console.WriteLine("Authorization revoked successfully");
                Console.WriteLine("-----------------------------------");
            }
            #endregion
        }
        catch (SimklException ex)
        {
            ex.WriteExceptionInformation();
        }

        Console.WriteLine();
    }

    private static Dictionary<string, string> ParseQuery(string? url)
    {
        var values = new Dictionary<string, string>();

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            return values;

        foreach (string parameter in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] keyValue = parameter.Split('=', 2);
            values[Uri.UnescapeDataString(keyValue[0])] = keyValue.Length > 1 ? Uri.UnescapeDataString(keyValue[1]) : string.Empty;
        }

        return values;
    }
}
