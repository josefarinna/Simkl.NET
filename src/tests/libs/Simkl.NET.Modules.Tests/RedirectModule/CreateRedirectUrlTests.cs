namespace SimklNET.RedirectModule
{
    public sealed class CreateRedirectUrlTests
    {
        [Theory]
        [InlineData(SimklRedirectTarget.Simkl, "to=simkl&imdb=tt0944947")]
        [InlineData(SimklRedirectTarget.Trailer, "to=trailer&imdb=tt0944947")]
        [InlineData(SimklRedirectTarget.Twitter, "to=twitter&imdb=tt0944947")]
        [InlineData(SimklRedirectTarget.Watched, "to=watched&imdb=tt0944947")]
        public void TestCreateRedirectUrl(SimklRedirectTarget target, string expectedQuery)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.AppName = "my-app";
            client.AppVersion = "1.0";

            string url = client.Redirect.CreateRedirectUrl(new SimklRedirectParameters { IMDBID = "tt0944947" }, target);

            url.ShouldBe($"https://api.simkl.com/redirect?{expectedQuery}&client_id={Uri.EscapeDataString(TestConstants.ClientID)}&app-name=my-app&app-version=1.0");
        }

        [Fact]
        public void TestCreateRedirectUrlWithAllParameters()
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            var parameters = new SimklRedirectParameters
            {
                IMDBID = "tt0944947",
                Title = "Game of Thrones",
                Type = SimklRedirectItemType.TV,
                Season = 1,
                Episode = 3,
                EpisodeTitle = "Lord Snow"
            };

            string url = client.Redirect.CreateRedirectUrl(parameters, SimklRedirectTarget.Watched);

            url.ShouldStartWith("https://api.simkl.com/redirect?to=watched&imdb=tt0944947&title=Game%20of%20Thrones&type=tv&season=1&episode=3&ep_title=Lord%20Snow&client_id=");
        }

        [Fact]
        public void TestCreateRedirectUrlThrowsArgumentException()
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            Should.Throw<ArgumentNullException>(() => client.Redirect.CreateRedirectUrl(null!));
            Should.Throw<ArgumentException>(() => client.Redirect.CreateRedirectUrl(new SimklRedirectParameters { Year = 2010 }));
            Should.Throw<ArgumentOutOfRangeException>(() => client.Redirect.CreateRedirectUrl(new SimklRedirectParameters { SimklID = 17465, Season = 0, Episode = 5 }));
            Should.Throw<SimklRequestValidationException>(() => client.Redirect.CreateRedirectUrl(new SimklRedirectParameters { SimklID = 17465 }, SimklRedirectTarget.Unspecified));
        }
    }
}
