using SimklNET;

namespace Simkl.NET.Examples.Helper;

internal static class SimklExceptionExtensions
{
    internal static void WriteExceptionInformation(this SimklException exception)
    {
        Console.WriteLine("-------------- Simkl Exception --------------");
        Console.WriteLine($"Exception type: {exception.GetType().Name}");
        Console.WriteLine($"Exception message: {exception.Message}");

        if (exception is SimklApiException apiException)
        {
            Console.WriteLine($"Status code: {(int)apiException.StatusCode} {apiException.ReasonPhrase}");
            Console.WriteLine($"Simkl error: {apiException.Error} - {apiException.ErrorMessage}");
        }

        Console.WriteLine("---------------------------------------------");
    }

    internal static void WriteAuthorizationInformation(this SimklAuthorization authorization)
    {
        Console.WriteLine($"Created (UTC): {authorization.CreatedAtDateTime}");
        Console.WriteLine($"Access Scope: {authorization.Scope?.DisplayName()}");
        Console.WriteLine($"Token Type: {authorization.TokenType?.DisplayName()}");
        Console.WriteLine($"Refresh Possible: {authorization.IsRefreshPossible}");
        Console.WriteLine($"Valid: {authorization.IsValid}");
        Console.WriteLine($"Access Token: {authorization.AccessToken}");
        Console.WriteLine($"Refresh Token: {authorization.RefreshToken}");
        Console.WriteLine($"Token Expired: {authorization.IsExpired}");

        TimeSpan remaining = authorization.CreatedAtDateTime.AddSeconds(authorization.ExpiresInSeconds) - DateTime.UtcNow;

        if (remaining < TimeSpan.Zero)
            remaining = TimeSpan.Zero;

        Console.WriteLine($"Expires in {remaining.Days} Days, {remaining.Hours} Hours, {remaining.Minutes} Minutes");
    }
}
