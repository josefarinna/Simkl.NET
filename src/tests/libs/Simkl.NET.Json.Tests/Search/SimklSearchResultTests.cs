namespace SimklNET.Json.Search
{
    public sealed class SimklSearchResultTests
    {
        [Fact]
        public void TestSimklSearchResultDefaultConstructor()
        {
            var result = new SimklSearchResult();

            result.Title.ShouldBeNull();
            result.TitleRomaji.ShouldBeNull();
            result.TitleEnglish.ShouldBeNull();
            result.Year.ShouldBeNull();
            result.EndpointType.ShouldBeNull();
            result.AnimeType.ShouldBeNull();
            result.Poster.ShouldBeNull();
            result.AllTitles.ShouldBeNull();
            result.Url.ShouldBeNull();
            result.EpisodeCount.ShouldBeNull();
            result.Rank.ShouldBeNull();
            result.Status.ShouldBeNull();
            result.Ratings.ShouldBeNull();
            result.IDs.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSearchResultsFromJson()
        {
            IReadOnlyList<SimklSearchResult>? results = await TestUtility.DeserializeJsonListAsync<SimklSearchResult>("Search\\search_text.json");

            results.ShouldNotBeNull();
            results.Count.ShouldBe(3);

            SimklSearchResult movie = results[0];
            movie.Title.ShouldBe("Inception");
            movie.TitleRomaji.ShouldBeNull();
            movie.TitleEnglish.ShouldBeNull();
            movie.Year.ShouldBe(2010);
            movie.EndpointType.ShouldBe("movies");
            movie.AnimeType.ShouldBeNull();
            movie.Poster.ShouldBe("13/134621776735ba40e1");
            movie.AllTitles.ShouldBe(["Inception", "El Origen", "Origine"]);
            movie.Url.ShouldBe("/movies/472214/inception");
            movie.EpisodeCount.ShouldBeNull();
            movie.Rank.ShouldBe(19U);
            movie.Status.ShouldBeNull();
            movie.Ratings.ShouldNotBeNull();
            movie.Ratings.Simkl.ShouldNotBeNull();
            movie.Ratings.Simkl.Rating.ShouldBe(8.6f);
            movie.Ratings.Simkl.Votes.ShouldBe(15681U);
            movie.Ratings.Simkl.Rank.ShouldBeNull();
            movie.Ratings.IMDB.ShouldNotBeNull();
            movie.Ratings.IMDB.Rating.ShouldBe(8.8f);
            movie.Ratings.IMDB.Votes.ShouldBe(2898363U);
            movie.Ratings.MAL.ShouldBeNull();
            movie.IDs.ShouldNotBeNull();
            movie.IDs.SimklID.ShouldBe(472214U);
            movie.IDs.Slug.ShouldBe("inception");
            movie.IDs.TMDB.ShouldBe("27205");

            SimklSearchResult show = results[1];
            show.Title.ShouldBe("Dexter: Resurrection");
            show.Year.ShouldBe(2025);
            show.EndpointType.ShouldBe("tv");
            show.Poster.ShouldBe("18/18173201769dccc96a");
            show.AllTitles.ShouldBeNull();
            show.Url.ShouldBe("/tv/2693509/dexter-resurrection");
            show.EpisodeCount.ShouldBe(20U);
            show.Rank.ShouldBe(59U);
            show.Status.ShouldBe("airing");
            show.Ratings.ShouldNotBeNull();
            show.Ratings.IMDB.ShouldNotBeNull();
            show.Ratings.IMDB.Rating.ShouldBe(9f);
            show.IDs.ShouldNotBeNull();
            show.IDs.SimklID.ShouldBe(2693509U);
            show.IDs.Slug.ShouldBe("dexter-resurrection");
            show.IDs.TMDB.ShouldBe("259909");

            SimklSearchResult anime = results[2];
            anime.Title.ShouldBe("Naruto Shippuuden");
            anime.TitleRomaji.ShouldBe("Naruto Shippuuden");
            anime.TitleEnglish.ShouldBe("Naruto Shippuden S2");
            anime.Year.ShouldBe(2007);
            anime.EndpointType.ShouldBe("anime");
            anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            anime.AllTitles.ShouldNotBeNull();
            anime.AllTitles.Count.ShouldBe(2);
            anime.EpisodeCount.ShouldBe(500U);
            anime.Rank.ShouldBe(650U);
            anime.Status.ShouldBe("ended");
            anime.Ratings.ShouldNotBeNull();
            anime.Ratings.MAL.ShouldNotBeNull();
            anime.Ratings.MAL.Rating.ShouldBe(8f);
            anime.Ratings.MAL.Votes.ShouldBe(2186268U);
            anime.Ratings.MAL.Rank.ShouldBe(729U);
            anime.IDs.ShouldNotBeNull();
            anime.IDs.SimklID.ShouldBe(40053U);
        }

        [Fact]
        public void TestSimklSearchResultToJson()
        {
            var result = new SimklSearchResult
            {
                Title = "Naruto",
                TitleEnglish = "Naruto",
                EndpointType = "anime",
                AnimeType = SimklAnimeType.TV,
                EpisodeCount = 220,
                IDs = new SimklIDs { SimklID = 39508 }
            };

            TestUtility.SerializeObject(result)
                .ShouldBe("""{"title":"Naruto","title_en":"Naruto","endpoint_type":"anime","type":"tv","ep_count":220,"ids":{"simkl_id":39508}}""");
        }
    }
}
