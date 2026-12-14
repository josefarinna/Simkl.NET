namespace SimklNET.Json.Scrobble
{
    public sealed class SimklScrobbleTests
    {
        [Fact]
        public void TestSimklScrobbleDefaultConstructor()
        {
            var scrobble = new SimklScrobble();

            scrobble.ID.ShouldBeNull();
            scrobble.Action.ShouldBeNull();
            scrobble.Progress.ShouldBeNull();
            scrobble.Movie.ShouldBeNull();
            scrobble.Show.ShouldBeNull();
            scrobble.Anime.ShouldBeNull();
            scrobble.Episode.ShouldBeNull();
            scrobble.RewatchID.ShouldBeNull();
            scrobble.RewatchStatus.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklScrobbleStartFromJson()
        {
            SimklScrobble? scrobble = await TestUtility.DeserializeJsonAsync<SimklScrobble>("Scrobble\\start.json");

            scrobble.ShouldNotBeNull();
            scrobble.ID.ShouldBe(0U);
            scrobble.Action.ShouldBe(SimklScrobbleAction.Start);
            scrobble.Progress.ShouldBe(25f);
            scrobble.Movie.ShouldBeNull();
            scrobble.Show.ShouldBeNull();
            scrobble.RewatchID.ShouldBeNull();
            scrobble.RewatchStatus.ShouldBeNull();

            scrobble.Episode.ShouldNotBeNull();
            scrobble.Episode.Season.ShouldBe(1);
            scrobble.Episode.Number.ShouldBe(1);
            scrobble.Episode.Title.ShouldBe("Cruelty");
            scrobble.Episode.TVDBSeason.ShouldBe(1);
            scrobble.Episode.TVDBNumber.ShouldBe(1);
            scrobble.Episode.IDs.ShouldBeNull();

            scrobble.Anime.ShouldNotBeNull();
            scrobble.Anime.Title.ShouldBe("Kimetsu no Yaiba");
            scrobble.Anime.Year.ShouldBe(2019);
            scrobble.Anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            scrobble.Anime.IDs.ShouldNotBeNull();
            scrobble.Anime.IDs.Simkl.ShouldBe(831411U);
            scrobble.Anime.IDs.Slug.ShouldBe("kimetsu-no-yaiba");
            scrobble.Anime.IDs.MAL.ShouldBe("38000");
            scrobble.Anime.IDs.AniDB.ShouldBe("14107");
            scrobble.Anime.IDs.TVDB.ShouldBe("348545");
            scrobble.Anime.IDs.TMDB.ShouldBe("85937");
            scrobble.Anime.IDs.IMDB.ShouldBe("tt9335498");
        }

        [Fact]
        public async Task TestSimklScrobblePauseFromJson()
        {
            SimklScrobble? scrobble = await TestUtility.DeserializeJsonAsync<SimklScrobble>("Scrobble\\pause.json");

            scrobble.ShouldNotBeNull();
            scrobble.ID.ShouldBe(35148628U);
            scrobble.Action.ShouldBe(SimklScrobbleAction.Pause);
            scrobble.Progress.ShouldBe(50f);
            scrobble.Episode.ShouldBeNull();
            scrobble.Show.ShouldBeNull();
            scrobble.Anime.ShouldBeNull();

            scrobble.Movie.ShouldNotBeNull();
            scrobble.Movie.Title.ShouldBe("Inception");
            scrobble.Movie.Year.ShouldBe(2010);
            scrobble.Movie.IDs.ShouldNotBeNull();
            scrobble.Movie.IDs.Simkl.ShouldBe(472214U);
            scrobble.Movie.IDs.Slug.ShouldBe("inception");
            scrobble.Movie.IDs.IMDB.ShouldBe("tt1375666");
            scrobble.Movie.IDs.TMDB.ShouldBe("27205");
            scrobble.Movie.IDs.Letterboxd.ShouldBe("inception");
            scrobble.Movie.IDs.TraktSlug.ShouldBe("inception-2010");
        }

        [Fact]
        public async Task TestSimklScrobbleStopFromJson()
        {
            SimklScrobble? scrobble = await TestUtility.DeserializeJsonAsync<SimklScrobble>("Scrobble\\stop.json");

            scrobble.ShouldNotBeNull();
            scrobble.ID.ShouldBe(35148720U);
            scrobble.Action.ShouldBe(SimklScrobbleAction.Scrobble);
            scrobble.Progress.ShouldBe(95f);
            scrobble.RewatchID.ShouldBe(265602U);
            scrobble.RewatchStatus.ShouldBe(SimklRewatchStatus.Active);

            scrobble.Episode.ShouldNotBeNull();
            scrobble.Episode.Season.ShouldBe(1);
            scrobble.Episode.Number.ShouldBe(1);
            scrobble.Episode.Title.ShouldBe("Yankee White");
            scrobble.Episode.TVDBSeason.ShouldBeNull();
            scrobble.Episode.TVDBNumber.ShouldBeNull();

            scrobble.Show.ShouldNotBeNull();
            scrobble.Show.Title.ShouldBe("NCIS");
            scrobble.Show.Year.ShouldBe(2003);
            scrobble.Show.IDs.ShouldNotBeNull();
            scrobble.Show.IDs.Simkl.ShouldBe(2131U);
            scrobble.Show.IDs.Slug.ShouldBe("ncis");
            scrobble.Show.IDs.IMDB.ShouldBe("tt0364845");
            scrobble.Show.IDs.TMDB.ShouldBe("4614");
            scrobble.Show.IDs.TVDB.ShouldBe("72108");
        }

        [Fact]
        public async Task TestSimklScrobbleCheckinFromJson()
        {
            SimklScrobble? scrobble = await TestUtility.DeserializeJsonAsync<SimklScrobble>("Scrobble\\checkin.json");

            scrobble.ShouldNotBeNull();
            scrobble.ID.ShouldBe(10916896U);
            scrobble.Action.ShouldBe(SimklScrobbleAction.Checkin);
            scrobble.Progress.ShouldBe(12.5f);

            scrobble.Movie.ShouldNotBeNull();
            scrobble.Movie.Title.ShouldBe("Dune: Part Two");
            scrobble.Movie.Year.ShouldBe(2024);
            scrobble.Movie.IDs.ShouldNotBeNull();
            scrobble.Movie.IDs.Simkl.ShouldBe(752138U);
            scrobble.Movie.IDs.Slug.ShouldBe("dune-part-two");
            scrobble.Movie.IDs.IMDB.ShouldBe("tt15239678");
            scrobble.Movie.IDs.TMDB.ShouldBe("693134");
        }

        [Fact]
        public void TestSimklScrobbleToJson()
        {
            var scrobble = new SimklScrobble
            {
                ID = 35145454,
                Action = SimklScrobbleAction.Scrobble,
                Progress = 95,
                Movie = new SimklMovie { Title = "Inception", Year = 2010, IDs = new SimklIDs { Simkl = 472214 } },
                RewatchID = 265600,
                RewatchStatus = SimklRewatchStatus.Completed
            };

            TestUtility.SerializeObject(scrobble).ShouldBe("""{"id":35145454,"action":"scrobble","progress":95,"movie":{"title":"Inception","year":2010,"ids":{"simkl":472214}},"rewatch_id":265600,"rewatch_status":"completed"}""");
        }

        [Fact]
        public async Task TestSimklErrorResponseOfScrobbleConflictFromJson()
        {
            SimklErrorResponse? errorResponse = await TestUtility.DeserializeJsonAsync<SimklErrorResponse>("Scrobble\\conflict.json");

            errorResponse.ShouldNotBeNull();
            errorResponse.Error.ShouldBeNull();
            errorResponse.WatchedAt.ShouldNotBeNull();
            errorResponse.WatchedAt.Value.ToUniversalTime().ShouldBe(new DateTime(2024, 5, 1, 23, 0, 0, DateTimeKind.Utc));
            errorResponse.ExpiresAt.ShouldNotBeNull();
            errorResponse.ExpiresAt.Value.ToUniversalTime().ShouldBe(new DateTime(2024, 5, 2, 0, 0, 0, DateTimeKind.Utc));
        }
    }
}
