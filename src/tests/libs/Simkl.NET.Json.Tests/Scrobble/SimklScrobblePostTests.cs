namespace SimklNET.Json.Scrobble
{
    public sealed class SimklScrobblePostTests
    {
        [Fact]
        public void TestSimklScrobblePostDefaultConstructor()
        {
            var post = new SimklScrobblePost();

            post.Progress.ShouldBeNull();
            post.Movie.ShouldBeNull();
            post.Show.ShouldBeNull();
            post.Anime.ShouldBeNull();
            post.Episode.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklScrobblePostFromJson()
        {
            SimklScrobblePost? post = await TestUtility.DeserializeJsonAsync<SimklScrobblePost>("Scrobble\\scrobblepost_request.json");

            post.ShouldNotBeNull();
            post.Progress.ShouldBe(25.5f);
            post.Movie.ShouldBeNull();
            post.Anime.ShouldBeNull();

            post.Show.ShouldNotBeNull();
            post.Show.Title.ShouldBe("The Walking Dead");
            post.Show.Year.ShouldBe(2010);
            post.Show.IDs.ShouldNotBeNull();
            post.Show.IDs.Simkl.ShouldBe(2090U);
            post.Show.IDs.IMDB.ShouldBe("tt1520211");
            post.Show.IDs.TVDB.ShouldBe("153021");

            post.Episode.ShouldNotBeNull();
            post.Episode.Season.ShouldBe(1U);
            post.Episode.Number.ShouldBe(3U);
            post.Episode.Title.ShouldBeNull();
            post.Episode.IDs.ShouldBeNull();

            Should.NotThrow(post.Validate);
        }

        [Fact]
        public async Task TestSimklScrobblePostSerialization()
        {
            var post = new SimklScrobblePost
            {
                Progress = 25.5f,
                Show = new SimklShow { Title = "The Walking Dead", Year = 2010, IDs = new SimklIDs { Simkl = 2090, IMDB = "tt1520211", TVDB = "153021" } },
                Episode = new SimklScrobbleEpisode { Season = 1, Number = 3 }
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Scrobble\\scrobblepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklScrobblePostSerializationOmitsNullValues()
        {
            var post = new SimklScrobblePost
            {
                Movie = new SimklMovie { IDs = new SimklIDs { Simkl = 752138 } }
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Scrobble\\scrobblepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklScrobblePostEpisodeWithIDsToJson()
        {
            var post = new SimklScrobblePost
            {
                Progress = 10,
                Anime = new SimklShow { IDs = new SimklIDs { AniDB = "14107" } },
                Episode = new SimklScrobbleEpisode { IDs = new SimklIDs { AniDB = "211717" } }
            };

            TestUtility.SerializeObject(post)
                .ShouldBe("""{"progress":10,"anime":{"ids":{"anidb":"14107"}},"episode":{"ids":{"anidb":"211717"}}}""");
        }

        [Fact]
        public void TestSimklScrobblePostEpisodeWithTMDBIDToJson()
        {
            var post = new SimklScrobblePost
            {
                Progress = 1,
                Show = new SimklShow { IDs = new SimklIDs { Simkl = 11121 } },
                Episode = new SimklScrobbleEpisode { IDs = new SimklIDs { TMDB = "62086" } }
            };

            Should.NotThrow(post.Validate);
            TestUtility.SerializeObject(post)
                .ShouldBe("""{"progress":1,"show":{"ids":{"simkl":11121}},"episode":{"ids":{"tmdb":"62086"}}}""");
        }

        [Fact]
        public void TestSimklScrobblePostWithTMDBSeasonsToJson()
        {
            var post = new SimklScrobblePost
            {
                Progress = 1,
                Show = new SimklShow { IDs = new SimklIDs { Simkl = 2779 }, UseTMDBSeasons = true },
                Episode = new SimklScrobbleEpisode { Season = 3, Number = 2 }
            };

            TestUtility.SerializeObject(post)
                .ShouldBe("""{"progress":1,"show":{"ids":{"simkl":2779},"use_tmdb_seasons":true},"episode":{"season":3,"number":2}}""");
        }

        [Fact]
        public void TestSimklScrobblePostValidate()
        {
            var ids = new SimklIDs { Simkl = 1 };

            Should.NotThrow(new SimklScrobblePost { Progress = 0, Movie = new SimklMovie { IDs = ids } }.Validate);
            Should.NotThrow(new SimklScrobblePost { Progress = 100, Movie = new SimklMovie { Title = "Inception" } }.Validate);
            Should.NotThrow(new SimklScrobblePost { Movie = new SimklMovie { IDs = ids } }.Validate);
            Should.NotThrow(new SimklScrobblePost { Progress = 5, Show = new SimklShow { IDs = ids }, Episode = new SimklScrobbleEpisode { Season = 0, Number = 1 } }.Validate);
            Should.NotThrow(new SimklScrobblePost { Progress = 5, Anime = new SimklShow { IDs = ids } }.Validate);
            Should.NotThrow(new SimklScrobblePost { Progress = 5, Anime = new SimklShow { IDs = ids }, Episode = new SimklScrobbleEpisode { Number = 12 } }.Validate);
            Should.NotThrow(new SimklScrobblePost { Progress = 5, Show = new SimklShow { IDs = ids }, Episode = new SimklScrobbleEpisode { IDs = new SimklIDs { TVDB = "1" } } }.Validate);
        }

        [Fact]
        public void TestSimklScrobblePostValidateThrowsPostValidationException()
        {
            var ids = new SimklIDs { Simkl = 1 };
            var episode = new SimklScrobbleEpisode { Season = 1, Number = 1 };

            SimklScrobblePost[] invalidPosts =
            [
                new SimklScrobblePost { Progress = 5 },
                new SimklScrobblePost { Progress = 5, Movie = new SimklMovie { IDs = ids }, Show = new SimklShow { IDs = ids }, Episode = episode },
                new SimklScrobblePost { Progress = -1, Movie = new SimklMovie { IDs = ids } },
                new SimklScrobblePost { Progress = 100.5f, Movie = new SimklMovie { IDs = ids } },
                new SimklScrobblePost { Progress = float.NaN, Movie = new SimklMovie { IDs = ids } },
                new SimklScrobblePost { Progress = 5, Movie = new SimklMovie() },
                new SimklScrobblePost { Progress = 5, Movie = new SimklMovie { Title = " " } },
                new SimklScrobblePost { Progress = 5, Movie = new SimklMovie { IDs = ids }, Episode = episode },
                new SimklScrobblePost { Progress = 5, Show = new SimklShow { IDs = ids } },
                new SimklScrobblePost { Progress = 5, Show = new SimklShow(), Episode = episode },
                new SimklScrobblePost { Progress = 5, Anime = new SimklShow() },
                new SimklScrobblePost { Progress = 5, Show = new SimklShow { IDs = ids }, Episode = new SimklScrobbleEpisode { Season = 1, Number = 0 } },
                new SimklScrobblePost { Progress = 5, Show = new SimklShow { IDs = ids }, Episode = new SimklScrobbleEpisode { Season = 1 } },
                new SimklScrobblePost { Progress = 5, Movie = new SimklMovie { IDs = new SimklIDs() } },
                new SimklScrobblePost { Progress = 5, Anime = new SimklShow { IDs = new SimklIDs { IMDB = " " } } },
                new SimklScrobblePost { Progress = 5, Show = new SimklShow { IDs = ids }, Episode = new SimklScrobbleEpisode { Season = 1, IDs = new SimklIDs() } }
            ];

            foreach (SimklScrobblePost post in invalidPosts)
                Should.Throw<SimklPostValidationException>(post.Validate);
        }
    }
}
