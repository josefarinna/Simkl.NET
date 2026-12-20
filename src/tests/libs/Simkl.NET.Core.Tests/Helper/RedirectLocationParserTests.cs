namespace SimklNET.Helper
{
    public sealed class RedirectLocationParserTests
    {
        [Theory]
        [InlineData("https://simkl.com/tv/17465/game-of-thrones", 17465U, SimklMediaType.TV, null, null)]
        [InlineData("https://simkl.com/tv/17465/game-of-thrones/season-1/episode-3/", 17465U, SimklMediaType.TV, 1U, 3U)]
        [InlineData("https://SIMKL.com/Movies/472214/inception", 472214U, SimklMediaType.Movie, null, null)]
        [InlineData("https://simkl.com/anime/37226/sword-art-online/episode-12", 37226U, SimklMediaType.Anime, null, 12U)]
        [InlineData("https://www.simkl.com/anime/37226", 37226U, SimklMediaType.Anime, null, null)]
        [InlineData("https://simkl.com/tv/17465/game-of-thrones/trailer", 17465U, SimklMediaType.TV, null, null)]
        [InlineData("https://simkl.com/movies/1441972/episode-1", 1441972U, SimklMediaType.Movie, null, null)]
        [InlineData("https://simkl.com/movies/1441972/episode-1/season-2/episode-3/", 1441972U, SimklMediaType.Movie, null, null)]
        [InlineData("https://simkl.com/tv/12345/season-2", 12345U, SimklMediaType.TV, null, null)]
        [InlineData("https://simkl.com/anime/12345/episode-2/episode-7/", 12345U, SimklMediaType.Anime, null, 7U)]
        [InlineData("https://simkl.com/tv/17465/game-of-thrones/season-x/episode-", 17465U, SimklMediaType.TV, null, null)]
        [InlineData("https://simkl.com", null, null, null, null)]
        [InlineData("https://simkl.com/search/?type=tv&q=x", null, null, null, null)]
        [InlineData("https://simkl.com/tv/abc/game-of-thrones", null, null, null, null)]
        [InlineData("https://simkl.com/people/123/someone", null, null, null, null)]
        [InlineData("https://notsimkl.com/tv/17465/game-of-thrones", null, null, null, null)]
        [InlineData("https://www.youtube.com/watch?v=abc", null, null, null, null)]
        public void TestParse(string location, uint? expectedSimklID, SimklMediaType? expectedType, uint? expectedSeason, uint? expectedEpisode)
        {
            SimklRedirect redirect = RedirectLocationParser.Parse(new Uri(location));

            redirect.Url.ShouldBe(new Uri(location).AbsoluteUri);
            redirect.SimklID.ShouldBe(expectedSimklID);
            redirect.Type.ShouldBe(expectedType);
            redirect.Season.ShouldBe(expectedSeason);
            redirect.Episode.ShouldBe(expectedEpisode);
        }

        [Fact]
        public void TestParseRelativeLocation()
        {
            SimklRedirect redirect = RedirectLocationParser.Parse(new Uri("/tv/17465/game-of-thrones", UriKind.Relative));

            redirect.Url.ShouldBe("/tv/17465/game-of-thrones");
            redirect.SimklID.ShouldBeNull();
        }
    }
}
