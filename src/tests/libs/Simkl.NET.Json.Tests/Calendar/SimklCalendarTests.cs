using System.Text.Json;

namespace SimklNET.Json.Calendar
{
    public sealed class SimklCalendarTests
    {
        [Fact]
        public void TestSimklCalendarDefaultConstructor()
        {
            var calendar = new SimklCalendar();

            calendar.Calendar.ShouldBeNull();
            calendar.Metadata.ShouldBeNull();
            calendar.GetItem(new SimklCalendarEntry { SimklID = 1 }).ShouldBeNull();

            var entry = new SimklCalendarEntry();

            entry.SimklID.ShouldBeNull();
            entry.Date.ShouldBeNull();
            entry.FinaleType.ShouldBeNull();
            entry.Episode.ShouldBeNull();

            var episode = new SimklCalendarEpisode();

            episode.Season.ShouldBeNull();
            episode.Number.ShouldBeNull();
            episode.Title.ShouldBeNull();
            episode.Runtime.ShouldBeNull();
            episode.Url.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCalendarTVFromJson()
        {
            SimklCalendar? calendar = await TestUtility.DeserializeJsonAsync<SimklCalendar>("Calendar\\tv.json");

            calendar.ShouldNotBeNull();
            AssertTVCalendar(calendar);
        }

        [Fact]
        public async Task TestSimklCalendarAnimeFromJson()
        {
            SimklCalendar? calendar = await TestUtility.DeserializeJsonAsync<SimklCalendar>("Calendar\\anime.json");

            calendar.ShouldNotBeNull();
            calendar.Calendar.ShouldNotBeNull();
            calendar.Calendar.Count.ShouldBe(1);

            SimklCalendarEntry special = calendar.Calendar[0];

            special.SimklID.ShouldBe(3029646U);
            special.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T16:15:00Z"));
            special.FinaleType.ShouldBeNull();
            special.Episode.ShouldNotBeNull();
            special.Episode.Season.ShouldBe(0U);
            special.Episode.Number.ShouldBe(11U);
            special.Episode.Title.ShouldBe("Omake Shorts 11");
            special.Episode.Runtime.ShouldBe(15U);
            special.Episode.Url.ShouldBe("https://simkl.com/anime/3029646/dark-summoner-to-dekite-iru/season-0/episode-11/");

            calendar.Metadata.ShouldNotBeNull();
            calendar.Metadata.Count.ShouldBe(1);

            SimklCatalogItem? anime = calendar.GetItem(special);

            anime.ShouldNotBeNull();
            anime.Title.ShouldBe("I'm Dating a Dark Summoner");
            anime.TitleRomaji.ShouldBe("Dark Summoner to Dekite Iru");
            anime.Url.ShouldBe("/anime/3029646/dark-summoner-to-dekite-iru");
            anime.AltTitles.ShouldNotBeNull();
            anime.AltTitles.Count.ShouldBe(2);
            anime.AltTitles[0].Name.ShouldBe("ダークサモナーとデキている");
            anime.AltTitles[0].LanguageCode.ShouldBe(25);
            anime.AltTitles[1].Name.ShouldBe("与暗黑召唤师秘密恋爱中");
            anime.AltTitles[1].LanguageCode.ShouldBe(27);
            anime.Poster.ShouldBe("20/20670891115c6c054c");
            anime.Fanart.ShouldBe("20/20808855bdfcddff18");
            anime.Logo.ShouldBe("21/21150321c6887d3165");
            anime.IDs.ShouldNotBeNull();
            anime.IDs.SimklID.ShouldBe(3029646U);
            anime.IDs.Slug.ShouldBe("dark-summoner-to-dekite-iru");
            anime.IDs.IMDB.ShouldBe("tt43650323");
            anime.IDs.AniList.ShouldBe("208025");
            anime.IDs.MAL.ShouldBe("63509");
            anime.IDs.AniDB.ShouldBe("19908");
            anime.IDs.TMDB.ShouldBe("335790");
            anime.IDs.TVDB.ShouldBe("474294");
            anime.IDs.TVDBSlug.ShouldBe("dark-summoner-to-dekiteiru-474294");
            anime.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-10-04T16:15:00Z"));
            anime.Rank.ShouldBe(4627U);
            anime.DropRate.ShouldBe("6.6%");
            anime.Watched.ShouldBe(1012U);
            anime.PlanToWatch.ShouldBe(415U);
            anime.Watching.ShouldBe(1013U);
            anime.Completed.ShouldBe(0U);
            anime.Ratings!.Simkl!.Rating.ShouldBe(6.9f);
            anime.Ratings.Simkl.Votes.ShouldBe(42U);
            anime.Ratings.MAL!.Rating.ShouldBe(6.8f);
            anime.Ratings.MAL.Votes.ShouldBe(3460U);
            anime.Country.ShouldBe("jp");
            anime.OriginalLanguage.ShouldBe("ja");
            anime.Runtime.ShouldBe("15m");
            anime.Status.ShouldBe("ongoing");
            anime.AnimeType.ShouldBe(SimklAnimeType.ONA);
            anime.TotalEpisodes.ShouldBe(12U);
            anime.Network.ShouldBe("Tokyo MX");
            anime.Genres.ShouldBe(["Comedy", "Ecchi", "Fantasy"]);
            anime.Trailer.ShouldBe("k9lQpVYUoE4");
        }

        [Fact]
        public async Task TestSimklCalendarMoviesFromJson()
        {
            SimklCalendar? calendar = await TestUtility.DeserializeJsonAsync<SimklCalendar>("Calendar\\movies.json");

            calendar.ShouldNotBeNull();
            calendar.Calendar.ShouldNotBeNull();
            calendar.Calendar.Count.ShouldBe(1);

            SimklCalendarEntry release = calendar.Calendar[0];

            release.SimklID.ShouldBe(3350021U);
            release.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T05:00:00Z"));
            release.FinaleType.ShouldBeNull();
            release.Episode.ShouldBeNull();

            SimklCatalogItem? movie = calendar.GetItem(release);

            movie.ShouldNotBeNull();
            movie.Title.ShouldBe("APC Doomsday");
            movie.Url.ShouldBe("/movies/3350021/apc-doomsday");
            movie.AltTitles.ShouldNotBeNull();
            movie.AltTitles.ShouldBeEmpty();
            movie.Poster.ShouldBe("21/213198774e9b9298fb");
            movie.Fanart.ShouldBe("21/2146490729acc5c7a8");
            movie.Logo.ShouldBeNull();
            movie.IDs.ShouldNotBeNull();
            movie.IDs.SimklID.ShouldBe(3350021U);
            movie.IDs.Slug.ShouldBe("apc-doomsday");
            movie.IDs.TMDB.ShouldBe("1842347");
            movie.IDs.Letterboxd.ShouldBe("apc-doomsday");
            movie.IDs.IMDB.ShouldBeNull();
            movie.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T17:00:00Z"));
            movie.Rank.ShouldBeNull();
            movie.DropRate.ShouldBe("-");
            movie.Watched.ShouldBeNull();
            movie.PlanToWatch.ShouldBe(1U);
            movie.Watching.ShouldBe(0U);
            movie.Completed.ShouldBe(0U);
            movie.Ratings!.Simkl!.Rating.ShouldBeNull();
            movie.Ratings.Simkl.Votes.ShouldBeNull();
            movie.Ratings.IMDB!.Rating.ShouldBeNull();
            movie.Ratings.IMDB.Votes.ShouldBe(6U);
            movie.Country.ShouldBeNull();
            movie.OriginalLanguage.ShouldBe("en");
            movie.Runtime.ShouldBeNull();
            movie.Status.ShouldBe("premiere");
            movie.DVDDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T00:00:00Z"));
            movie.Genres.ShouldNotBeNull();
            movie.Genres.ShouldBeEmpty();
            movie.Trailer.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCalendarToJson()
        {
            SimklCalendar? calendar = await TestUtility.DeserializeJsonAsync<SimklCalendar>("Calendar\\tv.json");
            calendar.ShouldNotBeNull();

            string json = TestUtility.SerializeObject(calendar);

            json.ShouldContain("\"metadata\":{\"2074549\":{");
            json.ShouldContain("\"simkl_id\":1984173");
            json.ShouldContain("\"episode\":{\"season\":4,\"episode\":13,");
            json.ShouldContain("\"release_date\":\"2026-12-05T00:00:00Z\"");

            SimklCalendar? roundTrip = JsonSerializer.Deserialize<SimklCalendar>(json, Constants.Json.JsonOptions);

            roundTrip.ShouldNotBeNull();
            roundTrip.Calendar![1].FinaleType.ShouldBe(SimklFinaleType.SeasonFinale);
            roundTrip.Calendar[1].Episode!.Number.ShouldBe(43U);
            roundTrip.GetItem(roundTrip.Calendar[0])!.Title.ShouldBe("24-stjerners julekalender (NO)");
            roundTrip.GetItem(roundTrip.Calendar[2])!.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-05T00:00:00Z"));
        }

        private static void AssertTVCalendar(SimklCalendar calendar)
        {
            calendar.Calendar.ShouldNotBeNull();
            calendar.Calendar.Count.ShouldBe(3);

            SimklCalendarEntry regular = calendar.Calendar[0];

            regular.SimklID.ShouldBe(2074549U);
            regular.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T05:00:00Z"));
            regular.FinaleType.ShouldBeNull();
            regular.Episode.ShouldNotBeNull();
            regular.Episode.Season.ShouldBe(4U);
            regular.Episode.Number.ShouldBe(13U);
            regular.Episode.Title.ShouldBe("Episode 13");
            regular.Episode.Runtime.ShouldBe(20U);
            regular.Episode.Url.ShouldBe("https://simkl.com/tv/2074549/24-stjerners-julekalender-no/season-4/episode-13/");

            SimklCalendarEntry finale = calendar.Calendar[1];

            finale.SimklID.ShouldBe(1984173U);
            finale.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T09:00:00Z"));
            finale.FinaleType.ShouldBe(SimklFinaleType.SeasonFinale);
            finale.Episode.ShouldNotBeNull();
            finale.Episode.Season.ShouldBe(2026U);
            finale.Episode.Number.ShouldBe(43U);
            finale.Episode.Title.ShouldBe("TBA");
            finale.Episode.Runtime.ShouldBeNull();
            finale.Episode.Url.ShouldBe("https://simkl.com/tv/1984173/sunday-with-laura-kuenssberg/season-2026/episode-43/");

            SimklCalendarEntry sparse = calendar.Calendar[2];

            sparse.SimklID.ShouldBe(3372557U);
            sparse.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-13T13:00:00Z"));
            sparse.Episode!.Season.ShouldBe(1U);
            sparse.Episode.Number.ShouldBe(2U);
            sparse.Episode.Runtime.ShouldBe(119U);

            calendar.Metadata.ShouldNotBeNull();
            calendar.Metadata.Count.ShouldBe(3);

            SimklCatalogItem? show = calendar.GetItem(regular);

            show.ShouldNotBeNull();
            show.Title.ShouldBe("24-stjerners julekalender (NO)");
            show.Url.ShouldBe("/tv/2074549/24-stjerners-julekalender-no");
            show.AltTitles.ShouldNotBeNull();
            show.AltTitles.Count.ShouldBe(1);
            show.AltTitles[0].Name.ShouldBe("24-stjerners julekalender");
            show.AltTitles[0].LanguageCode.ShouldBe(9);
            show.AltTitles[0].Type.ShouldBe("original");
            show.Poster.ShouldBe("16/16949047b81854aebe");
            show.Fanart.ShouldBe("13/13451541d00d37160b");
            show.Logo.ShouldBeNull();
            show.IDs.ShouldNotBeNull();
            show.IDs.SimklID.ShouldBe(2074549U);
            show.IDs.Slug.ShouldBe("24-stjerners-julekalender-no");
            show.IDs.IMDB.ShouldBe("tt24077200");
            show.IDs.TMDB.ShouldBe("214756");
            show.IDs.TVDB.ShouldBe("427954");
            show.IDs.TVDBSlug.ShouldBe("24-stjerners-julekalender");
            show.IDs.TraktSlug.ShouldBe("24-stjerners-julekalender");
            show.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2022-12-01T05:00:00Z"));
            show.Rank.ShouldBe(30078U);
            show.DropRate.ShouldBe("9.4%");
            show.Watched.ShouldBe(29U);
            show.PlanToWatch.ShouldBeNull();
            show.Watching.ShouldBe(29U);
            show.Completed.ShouldBe(0U);
            show.Ratings!.Simkl!.Rating.ShouldBe(6f);
            show.Ratings.Simkl.Votes.ShouldBe(2U);
            show.Ratings.IMDB!.Rating.ShouldBe(6.8f);
            show.Ratings.IMDB.Votes.ShouldBe(238U);
            show.Country.ShouldBe("no");
            show.OriginalLanguage.ShouldBe("no");
            show.Runtime.ShouldBe("20m");
            show.Status.ShouldBe("ongoing");
            show.TotalEpisodes.ShouldBe(96U);
            show.Network.ShouldBe("NRK1");
            show.Genres.ShouldBe(["Comedy", "Game Show", "Reality"]);
            show.Trailer.ShouldBeNull();

            SimklCatalogItem? finaleShow = calendar.GetItem(finale);

            finaleShow.ShouldNotBeNull();
            finaleShow.Title.ShouldBe("Sunday with Laura Kuenssberg");
            finaleShow.AltTitles.ShouldNotBeNull();
            finaleShow.AltTitles.ShouldBeEmpty();
            finaleShow.IDs!.SimklID.ShouldBe(1984173U);
            finaleShow.Network.ShouldBe("BBC One");
            finaleShow.TotalEpisodes.ShouldBe(187U);
            finaleShow.Trailer.ShouldBe("MO_HeFfkT4M");

            // A newly added title only has a few properties, a full URL and a date without time.
            SimklCatalogItem? sparseShow = calendar.GetItem(sparse);

            sparseShow.ShouldNotBeNull();
            sparseShow.Title.ShouldBe("Bondi: One Year On");
            sparseShow.Poster.ShouldBeNull();
            sparseShow.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-05T00:00:00Z"));
            sparseShow.Rank.ShouldBe(0U);
            sparseShow.Ratings!.Simkl!.Rating.ShouldBeNull();
            sparseShow.Ratings.Simkl.Votes.ShouldBeNull();
            sparseShow.Ratings.IMDB.ShouldBeNull();
            sparseShow.Url.ShouldBe("https://simkl.com/tv/3372557/bondi-one-year-on");
            sparseShow.IDs!.SimklID.ShouldBe(3372557U);
            sparseShow.IDs.Slug.ShouldBe("bondi-one-year-on");
            sparseShow.IDs.TMDB.ShouldBeNull();
            sparseShow.IDs.IMDB.ShouldBeNull();
            sparseShow.AltTitles.ShouldBeNull();
            sparseShow.Watching.ShouldBeNull();
            sparseShow.Genres.ShouldBeNull();
        }
    }
}
