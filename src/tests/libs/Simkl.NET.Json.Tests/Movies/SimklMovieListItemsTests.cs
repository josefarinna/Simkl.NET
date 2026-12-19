namespace SimklNET.Json.Movies
{
    // The model is shared with the TV endpoints. Only what differs for movies is tested here.
    public sealed class SimklMovieListItemsTests
    {
        [Fact]
        public async Task TestSimklBrowseItemOfMoviesArrayReader()
        {
            IReadOnlyList<SimklBrowseItem>? items = await TestUtility.DeserializeJsonListAsync<SimklBrowseItem>("Movies\\genres.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);

            SimklBrowseItem item = items[0];
            item.Title.ShouldBe("The Hunger Games");
            item.Year.ShouldBe(2012);
            item.Date.ShouldBe(TestUtility.ParseUTCDateTime("2012-03-12T04:00:00Z"));
            item.Url.ShouldBe("/movies/152218/the-hunger-games");
            item.Poster.ShouldBe("18/1844176137a96908f4");
            item.Fanart.ShouldBe("18/18441787d798a2d48d");
            item.IDs.ShouldNotBeNull();
            item.IDs.SimklID.ShouldBe(152218U);
            item.IDs.Slug.ShouldBe("the-hunger-games");
            item.IDs.TMDB.ShouldBe("70160");
            item.AnimeType.ShouldBeNull();
            item.Rank.ShouldBe(5077U);
            item.Ratings.ShouldNotBeNull();
            item.Ratings.Simkl.ShouldNotBeNull();
            item.Ratings.Simkl.Rating.ShouldBe(7.4f);
            item.Ratings.Simkl.Votes.ShouldBe(9431U);
            item.Ratings.IMDB.ShouldNotBeNull();
            item.Ratings.IMDB.Rating.ShouldBe(7.2f);
            item.Ratings.IMDB.Votes.ShouldBe(1117243U);
            item.Ratings.MAL.ShouldBeNull();

            SimklBrowseItem unranked = items[1];
            unranked.Title.ShouldBe("Guardians of the Forest");
            unranked.Date.ShouldBe(TestUtility.ParseUTCDateTime("2020-01-01T05:00:00Z"));
            unranked.Fanart.ShouldBe("");
            unranked.Rank.ShouldBeNull();
            unranked.Ratings.ShouldNotBeNull();
            unranked.Ratings.Simkl.ShouldNotBeNull();
            unranked.Ratings.Simkl.Votes.ShouldBe(0U);
        }
    }
}
