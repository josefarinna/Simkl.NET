namespace SimklNET.UsersModule
{
    public sealed class GetSettingsTests
    {
        [Fact]
        public async Task TestGetSettings()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Users\\settings.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("users/settings", responseContent);

            SimklResponse<SimklUserSettings> response = await client.Users.GetSettingsAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.User.ShouldNotBeNull();
            response.Content.User.Name.ShouldBe("Simkl User");
            response.Content.Account.ShouldNotBeNull();
            response.Content.Account.ID.ShouldBe(123456U);
            response.Content.Account.Type.ShouldBe(SimklAccountType.VIP);
            response.Content.Preferences.ShouldNotBeNull();
            response.Content.Preferences.DefaultWatchedDate!.TV.ShouldBe(SimklDefaultWatchedDate.Released);
        }
    }
}
