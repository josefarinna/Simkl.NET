namespace SimklNET.Json.Search
{
    public sealed class SimklSearchFileResultTests
    {
        [Fact]
        public void TestSimklSearchFileResultDefaultConstructor()
        {
            var result = new SimklSearchFileResult();

            result.Type.ShouldBeNull();
            result.Movie.ShouldBeNull();
            result.Show.ShouldBeNull();
            result.Episode.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSearchFileResultEpisodeFromJson()
        {
            SimklSearchFileResult? result = await TestUtility.DeserializeJsonAsync<SimklSearchFileResult>("Search\\search_file_episode.json");

            result.ShouldNotBeNull();
            result.Type.ShouldBe(SimklSearchFileType.Episode);
            result.Movie.ShouldBeNull();

            result.Show.ShouldNotBeNull();
            result.Show.Title.ShouldBe("Dexter");
            result.Show.Year.ShouldBe(2006);
            result.Show.IDs.ShouldNotBeNull();
            result.Show.IDs.Simkl.ShouldBe(9197U);
            result.Show.IDs.IMDB.ShouldBe("tt0773262");
            result.Show.IDs.TVDB.ShouldBe("79349");
            result.Show.IDs.TVDBSlug.ShouldBe("dexter");
            result.Show.IDs.TMDB.ShouldBe("1405");
            result.Show.IDs.TraktSlug.ShouldBe("dexter");

            result.Episode.ShouldNotBeNull();
            result.Episode.Title.ShouldBe("Crocodile");
            result.Episode.Season.ShouldBe(1);
            result.Episode.Number.ShouldBe(2);
            result.Episode.Multipart.ShouldBe(false);
            result.Episode.IDs.ShouldNotBeNull();
            result.Episode.IDs.Simkl.ShouldBe(741913U);
        }

        [Fact]
        public async Task TestSimklSearchFileResultMovieFromJson()
        {
            SimklSearchFileResult? result = await TestUtility.DeserializeJsonAsync<SimklSearchFileResult>("Search\\search_file_movie.json");

            result.ShouldNotBeNull();
            result.Type.ShouldBe(SimklSearchFileType.Movie);
            result.Show.ShouldBeNull();
            result.Episode.ShouldBeNull();

            result.Movie.ShouldNotBeNull();
            result.Movie.Title.ShouldBe("Inception");
            result.Movie.Year.ShouldBe(2010);
            result.Movie.IDs.ShouldNotBeNull();
            result.Movie.IDs.Simkl.ShouldBe(472214U);
            result.Movie.IDs.IMDB.ShouldBe("tt1375666");
            result.Movie.IDs.Letterboxd.ShouldBe("inception");
            result.Movie.IDs.TVDBSlug.ShouldBe("inception");
            result.Movie.IDs.TVDB.ShouldBe("113");
            result.Movie.IDs.TraktSlug.ShouldBe("inception-2010");
            result.Movie.IDs.TMDB.ShouldBe("27205");
            result.Movie.IDs.MDL.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSearchFileResultMovieWithMDLFromJson()
        {
            SimklSearchFileResult? result = await TestUtility.DeserializeJsonAsync<SimklSearchFileResult>("Search\\search_file_movie_mdl.json");

            result.ShouldNotBeNull();
            result.Type.ShouldBe(SimklSearchFileType.Movie);
            result.Movie.ShouldNotBeNull();
            result.Movie.Title.ShouldBe("Attack on Titan");
            result.Movie.Year.ShouldBe(2015);
            result.Movie.IDs.ShouldNotBeNull();
            result.Movie.IDs.Simkl.ShouldBe(424716U);
            result.Movie.IDs.MDL.ShouldBe("9624");
            result.Movie.IDs.TMDB.ShouldBe("295830");
        }

        [Fact]
        public async Task TestSimklSearchFileResultShowFromJson()
        {
            SimklSearchFileResult? result = await TestUtility.DeserializeJsonAsync<SimklSearchFileResult>("Search\\search_file_show.json");

            result.ShouldNotBeNull();
            result.Type.ShouldBe(SimklSearchFileType.Show);
            result.Movie.ShouldBeNull();
            result.Episode.ShouldBeNull();

            result.Show.ShouldNotBeNull();
            result.Show.Title.ShouldBe("Breaking Bad");
            result.Show.Year.ShouldBe(2008);
            result.Show.IDs.ShouldNotBeNull();
            result.Show.IDs.Simkl.ShouldBe(11121U);
            result.Show.IDs.IMDB.ShouldBe("tt0903747");
            result.Show.IDs.TVDB.ShouldBe("81189");
            result.Show.IDs.TVDBSlug.ShouldBe("breaking-bad");
            result.Show.IDs.TMDB.ShouldBe("1396");
            result.Show.IDs.TraktSlug.ShouldBe("breaking-bad");
        }

        [Fact]
        public void TestSimklSearchFileResultToJson()
        {
            var result = new SimklSearchFileResult
            {
                Type = SimklSearchFileType.Episode,
                Show = new SimklShow { Title = "Dexter", IDs = new SimklIDs { Simkl = 9197 } },
                Episode = new SimklSearchFileEpisode { Season = 1, Number = 2, Multipart = false, IDs = new SimklIDs { Simkl = 741913 } }
            };

            TestUtility.SerializeObject(result)
                .ShouldBe("""{"type":"episode","show":{"title":"Dexter","ids":{"simkl":9197}},"episode":{"season":1,"episode":2,"multipart":false,"ids":{"simkl":741913}}}""");
        }
    }
}
