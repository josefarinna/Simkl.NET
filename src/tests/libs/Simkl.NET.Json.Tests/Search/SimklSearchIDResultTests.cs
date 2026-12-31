namespace SimklNET.Json.Search
{
    public sealed class SimklSearchIDResultTests
    {
        [Fact]
        public void TestSimklSearchIDResultDefaultConstructor()
        {
            var result = new SimklSearchIDResult();

            result.Type.ShouldBeNull();
            result.Title.ShouldBeNull();
            result.Poster.ShouldBeNull();
            result.Year.ShouldBeNull();
            result.Status.ShouldBeNull();
            result.TotalEpisodes.ShouldBeNull();
            result.TotalSpecials.ShouldBeNull();
            result.AnimeType.ShouldBeNull();
            result.MAL.ShouldBeNull();
            result.IDs.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSearchIDResultsFromJson()
        {
            IReadOnlyList<SimklSearchIDResult>? results = await TestUtility.DeserializeJsonListAsync<SimklSearchIDResult>("Search/search_id.json");

            results.ShouldNotBeNull();
            results.Count.ShouldBe(2);

            SimklSearchIDResult anime = results[0];
            anime.Type.ShouldBe(SimklMediaType.Anime);
            anime.Title.ShouldBe("Naruto");
            anime.Poster.ShouldBe("11/11151378cbbf3e93e9");
            anime.Year.ShouldBe(2002);
            anime.Status.ShouldBe("ended");
            anime.TotalEpisodes.ShouldBe(220U);
            anime.TotalSpecials.ShouldBe(12U);
            anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            anime.MAL.ShouldNotBeNull();
            anime.MAL.ID.ShouldBe(20U);
            anime.MAL.Type.ShouldBe("tv");
            anime.IDs.ShouldNotBeNull();
            anime.IDs.Simkl.ShouldBe(39508U);
            anime.IDs.Slug.ShouldBe("naruto");

            SimklSearchIDResult movie = results[1];
            movie.Type.ShouldBe(SimklMediaType.Movie);
            movie.Title.ShouldBe("Inception");
            movie.Poster.ShouldBe("13/134621776735ba40e1");
            movie.Year.ShouldBe(2010);
            movie.Status.ShouldBe("released");
            movie.TotalEpisodes.ShouldBeNull();
            movie.TotalSpecials.ShouldBeNull();
            movie.AnimeType.ShouldBeNull();
            movie.MAL.ShouldBeNull();
            movie.IDs.ShouldNotBeNull();
            movie.IDs.Simkl.ShouldBe(472214U);
            movie.IDs.Slug.ShouldBe("inception");
        }
    }
}
