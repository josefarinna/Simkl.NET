using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Authentication;

internal static class AuthenticationDeviceExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Device Flow Example");
        Console.WriteLine();

        #region CreateClient
        Console.WriteLine("Please enter your Simkl Client ID:");
        string? clientID = Console.ReadLine();

        var client = new SimklClient(clientID!)
        {
            AppName = "simkl-net-examples",
            AppVersion = "1.0",
            UserAgent = "simkl-net-examples/1.0"
        };
        #endregion

        try
        {
            #region GenerateDevice
            SimklResponse<SimklDevice> deviceResponse = await client.Auth.GenerateDeviceAsync(SimklAccessScope.ReadWrite);
            SimklDevice device = deviceResponse.Content!;
            #endregion

            Console.WriteLine("-------------- Device created successfully --------------");
            Console.WriteLine($"Device Created (UTC): {device.CreatedAt}");
            Console.WriteLine($"Device expires in {device.ExpiresInSeconds} seconds");
            Console.WriteLine($"Device Interval: {device.IntervalInSeconds} seconds");
            Console.WriteLine("-------------------------------------------------------");

            #region ShowUserCode
            Console.WriteLine("You have to authenticate this application.");
            Console.WriteLine($"Please visit the following webpage: {device.VerificationUri}");
            Console.WriteLine($"Sign in and enter the following code: {device.UserCode}");
            Console.WriteLine($"Or visit this webpage, which already contains the code: {device.VerificationUriComplete}");
            #endregion

            #region PollForAuthorization
            // Polls until the user approves the request. Throws a SimklApiAuthenticationDeviceException,
            // if the device expires or the user denies the request.
            SimklResponse<SimklAuthorization> authorizationResponse = await client.Auth.PollForAuthorizationAsync();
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
}
