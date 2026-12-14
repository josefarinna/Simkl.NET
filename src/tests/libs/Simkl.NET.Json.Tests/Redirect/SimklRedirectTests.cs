namespace SimklNET.Json.Redirect
{
    public sealed class SimklRedirectTests
    {
        [Fact]
        public void TestSimklRedirectDefaultConstructor()
        {
            var redirect = new SimklRedirect();

            redirect.Url.ShouldBeNull();
            redirect.SimklID.ShouldBeNull();
            redirect.Type.ShouldBeNull();
            redirect.Season.ShouldBeNull();
            redirect.Episode.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklRedirectFromJson()
        {
            SimklRedirect? redirect = await TestUtility.DeserializeJsonAsync<SimklRedirect>("Redirect\\redirect.json");

            redirect.ShouldNotBeNull();
            redirect.Url.ShouldBe("https://simkl.com/tv/17465/game-of-thrones/season-1/episode-3/");
            redirect.SimklID.ShouldBe(17465U);
            redirect.Type.ShouldBe(SimklMediaType.TV);
            redirect.Season.ShouldBe(1U);
            redirect.Episode.ShouldBe(3U);
        }

        [Fact]
        public void TestSimklRedirectToJson()
            => TestUtility.SerializeObject(new SimklRedirect { Url = "https://simkl.com/movies/472214/inception", SimklID = 472214, Type = SimklMediaType.Movie })
                .ShouldBe("""{"url":"https://simkl.com/movies/472214/inception","simkl_id":472214,"type":"movie"}""");
    }
}
