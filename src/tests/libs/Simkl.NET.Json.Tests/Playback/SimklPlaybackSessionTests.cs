namespace SimklNET.Json.Playback
{
    public sealed class SimklPlaybackSessionTests
    {
        [Fact]
        public void TestSimklPlaybackSessionDefaultConstructor()
        {
            var session = new SimklPlaybackSession();

            session.ID.ShouldBeNull();
            session.Progress.ShouldBeNull();
            session.PausedAt.ShouldBeNull();
            session.Type.ShouldBeNull();
            session.Episode.ShouldBeNull();
            session.Movie.ShouldBeNull();
            session.Show.ShouldBeNull();
            session.Anime.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklPlaybackSessionsFromJson()
        {
            IReadOnlyList<SimklPlaybackSession>? sessions = await TestUtility.DeserializeJsonListAsync<SimklPlaybackSession>("Playback\\playback.json");

            sessions.ShouldNotBeNull();
            sessions.Count.ShouldBe(3);

            // Anime episode
            sessions[0].ID.ShouldBe(61873794U);
            sessions[0].Progress.ShouldBe(63f);
            sessions[0].PausedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-10-28T05:22:13Z"));
            sessions[0].Type.ShouldBe(SimklPlaybackItemType.Episode);
            sessions[0].Episode.ShouldNotBeNull();
            sessions[0].Episode!.Season.ShouldBe(1U);
            sessions[0].Episode!.Number.ShouldBe(3U);
            sessions[0].Episode!.Title.ShouldBe("Killing Magic");
            sessions[0].Episode!.TVDBSeason.ShouldBe(1U);
            sessions[0].Episode!.TVDBNumber.ShouldBe(3U);
            sessions[0].Movie.ShouldBeNull();
            sessions[0].Show.ShouldBeNull();
            sessions[0].Anime.ShouldNotBeNull();
            sessions[0].Anime!.Title.ShouldBe("Frieren: Beyond Journey's End");
            sessions[0].Anime!.Year.ShouldBe(2023);
            sessions[0].Anime!.AnimeType.ShouldBe(SimklAnimeType.TV);

            SimklIDs? animeIDs = sessions[0].Anime!.IDs;

            animeIDs.ShouldNotBeNull();
            animeIDs.Simkl.ShouldBe(1990194U);
            animeIDs.Slug.ShouldBe("sousou-no-frieren");
            animeIDs.MAL.ShouldBe("52991");
            animeIDs.IMDB.ShouldBe("tt22248376");
            animeIDs.AniList.ShouldBe("154587");
            animeIDs.Kitsu.ShouldBe("46474");
            animeIDs.AniDB.ShouldBe("17617");
            animeIDs.TMDB.ShouldBe("209867");
            animeIDs.TVDB.ShouldBe("424536");
            animeIDs.TVDBSlug.ShouldBe("sousou-no-frieren");
            animeIDs.TraktSlug.ShouldBe("frieren-beyond-journey-s-end");

            // Show episode
            sessions[1].ID.ShouldBe(61873788U);
            sessions[1].Progress.ShouldBe(22.25f);
            sessions[1].PausedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-10-28T05:22:12Z"));
            sessions[1].Type.ShouldBe(SimklPlaybackItemType.Episode);
            sessions[1].Episode!.Season.ShouldBe(1U);
            sessions[1].Episode!.Number.ShouldBe(2U);
            sessions[1].Episode!.Title.ShouldBe("Blood, Sweat, and Fears");
            sessions[1].Episode!.TVDBSeason.ShouldBeNull();
            sessions[1].Episode!.TVDBNumber.ShouldBeNull();
            sessions[1].Anime.ShouldBeNull();
            sessions[1].Show.ShouldNotBeNull();
            sessions[1].Show!.Title.ShouldBe("Coven Academy");
            sessions[1].Show!.Year.ShouldBe(2026);
            sessions[1].Show!.IDs!.Simkl.ShouldBe(2733977U);
            sessions[1].Show!.IDs!.Slug.ShouldBe("coven-academy");
            sessions[1].Show!.IDs!.IMDB.ShouldBe("tt36064406");

            // Movie
            sessions[2].ID.ShouldBe(61873782U);
            sessions[2].Progress.ShouldBe(41.5f);
            sessions[2].PausedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-10-28T05:22:11Z"));
            sessions[2].Type.ShouldBe(SimklPlaybackItemType.Movie);
            sessions[2].Episode.ShouldBeNull();
            sessions[2].Movie.ShouldNotBeNull();
            sessions[2].Movie!.Title.ShouldBe("Parasite");
            sessions[2].Movie!.Year.ShouldBe(2019);
            sessions[2].Movie!.IDs!.Simkl.ShouldBe(752138U);
            sessions[2].Movie!.IDs!.Slug.ShouldBe("parasite");
            sessions[2].Movie!.IDs!.IMDB.ShouldBe("tt6751668");
            sessions[2].Movie!.IDs!.MDLSlug.ShouldBe("23429-parasite");
            sessions[2].Movie!.IDs!.TMDB.ShouldBe("496243");
            sessions[2].Movie!.IDs!.Letterboxd.ShouldBe("parasite-2019");
        }
    }
}
