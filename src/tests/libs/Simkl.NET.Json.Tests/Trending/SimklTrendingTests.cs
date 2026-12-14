using System.Text.Json;

namespace SimklNET.Json.Trending
{
    public sealed class SimklTrendingTests
    {
        [Fact]
        public void TestSimklTrendingDefaultConstructor()
        {
            var trending = new SimklTrending();

            trending.Movies.ShouldBeNull();
            trending.Shows.ShouldBeNull();
            trending.Anime.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklTrendingFromJson()
        {
            SimklTrending? trending = await TestUtility.DeserializeJsonAsync<SimklTrending>("Trending\\trending.json");

            trending.ShouldNotBeNull();
            trending.Movies.ShouldNotBeNull();
            trending.Movies.Count.ShouldBe(1);
            trending.Shows.ShouldNotBeNull();
            trending.Shows.Count.ShouldBe(1);
            trending.Anime.ShouldNotBeNull();
            trending.Anime.Count.ShouldBe(1);

            AssertMovie(trending.Movies[0]);
            AssertShow(trending.Shows[0]);
            AssertAnime(trending.Anime[0]);
        }

        [Fact]
        public async Task TestSimklTrendingToJson()
        {
            SimklTrending? trending = await TestUtility.DeserializeJsonAsync<SimklTrending>("Trending\\trending.json");
            trending.ShouldNotBeNull();

            string json = TestUtility.SerializeObject(trending);

            json.ShouldContain("\"tv\":[");
            json.ShouldContain("\"simkl_id\":2693509");
            json.ShouldContain("\"release_date\":\"2026-12-11T00:00:00Z\"");
            json.ShouldContain("\"dvd_date\":\"2026-12-11T00:00:00Z\"");
            json.ShouldContain("\"lang\":30");

            SimklTrending? roundTrip = JsonSerializer.Deserialize<SimklTrending>(json, Constants.Json.JsonOptions);

            roundTrip.ShouldNotBeNull();
            AssertMovie(roundTrip.Movies![0]);
            AssertShow(roundTrip.Shows![0]);
            AssertAnime(roundTrip.Anime![0]);
        }

        private static void AssertMovie(SimklCatalogItem movie)
        {
            movie.Title.ShouldBe("Bad Day");
            movie.TitleRomaji.ShouldBeNull();
            movie.Url.ShouldBe("/movies/2862053/bad-day");
            movie.AltTitles.ShouldNotBeNull();
            movie.AltTitles.Count.ShouldBe(2);
            movie.AltTitles[0].Name.ShouldBe("Zlý deň");
            movie.AltTitles[0].LanguageCode.ShouldBe(30);
            movie.AltTitles[0].Type.ShouldBe("official");
            movie.AltTitles[1].Name.ShouldBe("배드 데이");
            movie.AltTitles[1].LanguageCode.ShouldBe(32);
            movie.AltTitles[1].Type.ShouldBe("official");
            movie.Poster.ShouldBe("21/2116858960a6af00ee");
            movie.Fanart.ShouldBe("21/2107283526e4aa1355");
            movie.Logo.ShouldBe("21/21454473728e5e1135");

            movie.IDs.ShouldNotBeNull();
            movie.IDs.SimklID.ShouldBe(2862053U);
            movie.IDs.Simkl.ShouldBeNull();
            movie.IDs.Slug.ShouldBe("bad-day");
            movie.IDs.IMDB.ShouldBe("tt37593192");
            movie.IDs.TMDB.ShouldBe("1515392");
            movie.IDs.TVDB.ShouldBe("369879");
            movie.IDs.TVDBSlug.ShouldBe("bad-day-2026");
            movie.IDs.Letterboxd.ShouldBe("bad-day-1");
            movie.IDs.MAL.ShouldBeNull();

            movie.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-11T00:00:00Z"));
            movie.Rank.ShouldBe(27030U);
            movie.DropRate.ShouldBe("0.5%");
            movie.Watched.ShouldBe(206U);
            movie.PlanToWatch.ShouldBe(329U);
            movie.Watching.ShouldBe(0U);
            movie.Completed.ShouldBe(728U);

            movie.Ratings.ShouldNotBeNull();
            movie.Ratings.Simkl.ShouldNotBeNull();
            movie.Ratings.Simkl.Rating.ShouldBe(6.5f);
            movie.Ratings.Simkl.Votes.ShouldBe(90U);
            movie.Ratings.IMDB.ShouldNotBeNull();
            movie.Ratings.IMDB.Rating.ShouldBe(5.8f);
            movie.Ratings.IMDB.Votes.ShouldBe(6119U);
            movie.Ratings.MAL.ShouldBeNull();

            movie.Country.ShouldBe("us");
            movie.OriginalLanguage.ShouldBe("en");
            movie.Runtime.ShouldBe("1h 43m");
            movie.Status.ShouldBe("premiere");
            movie.DVDDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-11T00:00:00Z"));
            movie.Certification.ShouldBe("PG-13");
            movie.Director.ShouldBe("Jake Szymanski");
            movie.Metadata.ShouldBe("December 11, 2026");
            movie.Overview.ShouldBe("On one of the worst and wildest days of her life, single mom Joy fights to keep one little promise to her daughter.");
            movie.Genres.ShouldBe(["Action", "Comedy"]);
            movie.Trailer.ShouldBe("zHSYXDLH4io");
            movie.Theater.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-11T00:00:00Z"));
            movie.TotalEpisodes.ShouldBeNull();
            movie.Network.ShouldBeNull();
            movie.AnimeType.ShouldBeNull();
            movie.SeasonNameYear.ShouldBeNull();
            movie.Studios.ShouldBeNull();
        }

        private static void AssertShow(SimklCatalogItem show)
        {
            show.Title.ShouldBe("Dexter: Resurrection");
            show.Url.ShouldBe("/tv/2693509/dexter-resurrection");
            show.AltTitles.ShouldNotBeNull();
            show.AltTitles.Count.ShouldBe(1);
            show.AltTitles[0].Name.ShouldBe("Декстер: Воскрешение");
            show.AltTitles[0].LanguageCode.ShouldBe(22);
            show.AltTitles[0].Type.ShouldBe("official");
            show.Poster.ShouldBe("18/18173201769dccc96a");
            show.Fanart.ShouldBe("17/1796784778cf8443e3");
            show.Logo.ShouldBe("21/2114998765c6679f8c");

            show.IDs.ShouldNotBeNull();
            show.IDs.SimklID.ShouldBe(2693509U);
            show.IDs.Slug.ShouldBe("dexter-resurrection");
            show.IDs.IMDB.ShouldBe("tt33043892");
            show.IDs.TMDB.ShouldBe("259909");
            show.IDs.TVDB.ShouldBe("452595");
            show.IDs.TVDBSlug.ShouldBe("dexter-resurrection");
            show.IDs.TraktSlug.ShouldBe("dexter-resurrection");

            show.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2025-07-14T00:00:00Z"));
            show.Rank.ShouldBe(59U);
            show.DropRate.ShouldBe("1.2%");
            show.Watched.ShouldBe(1172U);
            show.PlanToWatch.ShouldBe(4353U);
            show.Watching.ShouldBe(15898U);
            show.Completed.ShouldBe(0U);
            show.Ratings!.Simkl!.Rating.ShouldBe(8.64f);
            show.Ratings.Simkl.Votes.ShouldBe(1541U);
            show.Ratings.IMDB!.Rating.ShouldBe(9f);
            show.Ratings.IMDB.Votes.ShouldBe(172649U);
            show.Country.ShouldBe("us");
            show.OriginalLanguage.ShouldBe("en");
            show.Runtime.ShouldBe("56m");
            show.Status.ShouldBe("ongoing");
            show.TotalEpisodes.ShouldBe(20U);
            show.Network.ShouldBe("Paramount+ with Showtime");
            show.Certification.ShouldBe("TV-MA");
            show.Metadata.ShouldBe("2025 - Now • Paramount+ with Showtime • 20 episodes");
            show.Overview.ShouldNotBeNull();
            show.Overview.ShouldStartWith("Dexter Morgan awakens from a ten-week coma");
            show.Genres.ShouldBe(["Crime", "Drama", "Mystery"]);
            show.Trailer.ShouldBe("84o1Q6fB20k");
            show.DVDDate.ShouldBeNull();
            show.Theater.ShouldBeNull();
            show.Director.ShouldBeNull();
        }

        private static void AssertAnime(SimklCatalogItem anime)
        {
            anime.Title.ShouldBe("Overgeared");
            anime.TitleRomaji.ShouldBe("Tempal: Item no Chikara");
            anime.Url.ShouldBe("/anime/3140896/tempal-item-no-chikara");
            anime.AltTitles.ShouldNotBeNull();
            anime.AltTitles.Count.ShouldBe(1);
            anime.AltTitles[0].Name.ShouldBe("テムパル~アイテムの力~");
            anime.AltTitles[0].LanguageCode.ShouldBe(25);
            anime.Poster.ShouldBe("20/20754203d60227fb37");
            anime.Fanart.ShouldBe("20/200987230c5080f167");
            anime.Logo.ShouldBe("21/21149867933578972c");

            anime.IDs.ShouldNotBeNull();
            anime.IDs.SimklID.ShouldBe(3140896U);
            anime.IDs.Slug.ShouldBe("tempal-item-no-chikara");
            anime.IDs.MAL.ShouldBe("64340");
            anime.IDs.IMDB.ShouldBe("tt43691353");
            anime.IDs.AniDB.ShouldBe("20077");
            anime.IDs.TMDB.ShouldBe("324502");
            anime.IDs.TVDB.ShouldBe("478752");
            anime.IDs.TVDBSlug.ShouldBe("tempal-item-no-chikara");
            anime.IDs.TraktSlug.ShouldBe("overgeared");

            anime.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-09-27T00:00:00Z"));
            anime.Rank.ShouldBe(1203U);
            anime.DropRate.ShouldBe("0.8%");
            anime.Watched.ShouldBe(934U);
            anime.PlanToWatch.ShouldBe(929U);
            anime.Watching.ShouldBe(3737U);
            anime.Completed.ShouldBe(784U);
            anime.Ratings!.Simkl!.Rating.ShouldBe(8.02f);
            anime.Ratings.Simkl.Votes.ShouldBe(251U);
            anime.Ratings.IMDB.ShouldBeNull();
            anime.Ratings.MAL.ShouldNotBeNull();
            anime.Ratings.MAL.Rating.ShouldBe(7.8f);
            anime.Ratings.MAL.Votes.ShouldBe(30071U);
            anime.Country.ShouldBe("jp");
            anime.OriginalLanguage.ShouldBe("ja");
            anime.Runtime.ShouldBe("25m");
            anime.Status.ShouldBe("ended");
            anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            anime.TotalEpisodes.ShouldBe(12U);
            anime.Network.ShouldBe("Tokyo MX");
            anime.Certification.ShouldBe("PG-13");
            anime.Studios.ShouldNotBeNull();
            anime.Studios.Count.ShouldBe(1);
            anime.Studios[0].ID.ShouldBe(24U);
            anime.Studios[0].Name.ShouldBe("J.C.Staff");
            anime.SeasonNameYear.ShouldBe("Summer 2026");
            anime.Metadata.ShouldBe("2026 - 2026 • Tokyo MX • 12 episodes");
            anime.Overview.ShouldNotBeNull();
            anime.Overview.ShouldStartWith("Shin Youngwoo (a.k.a. Grid)");
            anime.Genres.ShouldBe(["Action", "Comedy", "Fantasy"]);
            anime.Trailer.ShouldBe("sOT9Jp8Sdj0");
        }
    }
}
