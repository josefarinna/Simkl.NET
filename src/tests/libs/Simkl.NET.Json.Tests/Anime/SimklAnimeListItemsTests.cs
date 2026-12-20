namespace SimklNET.Json.Anime
{
    // The models are shared with the TV endpoints. Only what differs for anime is tested here.
    public sealed class SimklAnimeListItemsTests
    {
        [Fact]
        public async Task TestSimklEpisodeOfAnimeArrayReader()
        {
            IReadOnlyList<SimklEpisode>? episodes = await TestUtility.DeserializeJsonListAsync<SimklEpisode>("Anime\\episodes.json");

            episodes.ShouldNotBeNull();
            episodes.Count.ShouldBe(3);
            episodes[0].Season.ShouldBeNull();
            episodes[0].Number.ShouldBe(1U);
            episodes[0].Type.ShouldBe(SimklEpisodeType.Episode);
            episodes[0].Date.ShouldBe(TestUtility.ParseUTCDateTime("2013-04-06T15:30:00Z"));
            episodes[0].TVDB.ShouldNotBeNull();
            episodes[0].TVDB!.Season.ShouldBe(1U);
            episodes[0].TVDB!.Episode.ShouldBe(1U);
            episodes[0].TMDB.ShouldNotBeNull();
            episodes[0].TMDB!.Season.ShouldBe(1U);
            episodes[0].TMDB!.Episode.ShouldBe(1U);
            episodes[1].TVDB!.Episode.ShouldBe(2U);
            episodes[1].TMDB!.Episode.ShouldBe(2U);
            episodes[2].Season.ShouldBe(0U);
            episodes[2].Type.ShouldBe(SimklEpisodeType.Special);
            episodes[2].TVDB.ShouldBeNull();
            episodes[2].TMDB.ShouldNotBeNull();
            episodes[2].TMDB!.Season.ShouldBe(0U);
            episodes[2].TMDB!.Episode.ShouldBe(1U);
        }

        [Fact]
        public async Task TestSimklAiringItemOfAnimeArrayReader()
        {
            IReadOnlyList<SimklAiringItem>? items = await TestUtility.DeserializeJsonListAsync<SimklAiringItem>("Anime\\airing.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].Title.ShouldBe("FX Fighter Kurumi-chan");
            items[0].Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-17T12:30:00Z"));
            items[0].AnimeType.ShouldBe(SimklAnimeType.TV);
            items[0].Episode.ShouldNotBeNull();
            items[0].Episode!.Season.ShouldBeNull();
            items[0].Episode!.Number.ShouldBe(12U);
            items[1].Date.ShouldBeNull();
            items[1].AnimeType.ShouldBe(SimklAnimeType.ONA);
        }

        [Fact]
        public async Task TestSimklBrowseItemOfAnimePremieresArrayReader()
        {
            IReadOnlyList<SimklBrowseItem>? items = await TestUtility.DeserializeJsonListAsync<SimklBrowseItem>("Anime\\premieres_new.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-10T15:00:00Z"));
            items[0].AnimeType.ShouldBe(SimklAnimeType.Movie);
            items[0].Rank.ShouldBe(3649U);
            items[0].Ratings.ShouldNotBeNull();
            items[0].Ratings!.MAL!.Rating.ShouldBe(7.5f);
            items[0].Ratings!.IMDB.ShouldBeNull();
            items[1].AnimeType.ShouldBe(SimklAnimeType.MusicVideo);
            items[1].Rank.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklBrowseItemOfBestAnimeArrayReader()
        {
            IReadOnlyList<SimklBrowseItem>? items = await TestUtility.DeserializeJsonListAsync<SimklBrowseItem>("Anime\\best.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(3);
            items[0].Votes.ShouldBe(3136955U);
            items[0].AnimeType.ShouldBeNull();
            items[1].Watched.ShouldBe(3326U);

            // Simkl answers with "-" instead of the rating, if MyAnimeList has none.
            items[2].Ratings!.MAL!.Rating.ShouldBeNull();
            items[2].Ratings!.MAL!.Votes.ShouldBe(0U);
            items[2].Ratings!.Simkl!.Rating.ShouldBe(8.3f);
        }
    }
}
