using System.Text.Json;
using SimklNET;

namespace Simkl.NET.Examples.Serialization;

internal static class SerializationExample
{
    private static readonly JsonSerializerOptions IndentedOptions = new() { WriteIndented = true };

    internal static void Run()
    {
        Console.WriteLine("Simkl.NET - Serialization Example");
        Console.WriteLine();

        #region CreateAuthorization
        SimklAuthorization fakeAuthorization = SimklAuthorization.CreateWith(DateTime.UtcNow, SimklAuthorization.DefaultExpiresInSeconds,
            "FakeAccessToken", "FakeRefreshToken");
        #endregion

        #region Serialize
        string fakeAuthorizationJson = JsonSerializer.Serialize(fakeAuthorization, IndentedOptions);

        Console.WriteLine("Serialized Fake Authorization:");
        Console.WriteLine(fakeAuthorizationJson);
        #endregion

        #region Deserialize
        SimklAuthorization? deserializedFakeAuthorization = JsonSerializer.Deserialize<SimklAuthorization>(fakeAuthorizationJson);

        if (deserializedFakeAuthorization != null)
        {
            Console.WriteLine("Deserialized Fake Authorization:");
            Console.WriteLine($"Created (UTC): {deserializedFakeAuthorization.CreatedAtDateTime}");
            Console.WriteLine($"Access Scope: {deserializedFakeAuthorization.Scope?.DisplayName()}");
            Console.WriteLine($"Token Type: {deserializedFakeAuthorization.TokenType?.DisplayName()}");
            Console.WriteLine($"Refresh Possible: {deserializedFakeAuthorization.IsRefreshPossible}");
            Console.WriteLine($"Valid: {deserializedFakeAuthorization.IsValid}");
            Console.WriteLine($"Access Token: {deserializedFakeAuthorization.AccessToken}");
            Console.WriteLine($"Refresh Token: {deserializedFakeAuthorization.RefreshToken}");
            Console.WriteLine($"Token Expired: {deserializedFakeAuthorization.IsExpired}");
            Console.WriteLine($"Expires in {deserializedFakeAuthorization.ExpiresInSeconds / 3600 / 24} days");
        }
        #endregion

        Console.WriteLine();
    }
}
