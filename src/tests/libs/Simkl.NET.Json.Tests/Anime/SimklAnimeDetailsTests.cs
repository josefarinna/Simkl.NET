using System.Text.Json;

namespace SimklNET.Json.Anime
{
    public sealed class SimklAnimeDetailsTests
    {
        [Fact]
        public void TestSimklAnimeDetailsDefaultConstructor()
        {
            var anime = new SimklAnimeDetails();

            anime.Title.ShouldBeNull();
            anime.EnglishTitle.ShouldBeNull();
            anime.AnimeType.ShouldBeNull();
            anime.Season.ShouldBeNull();
            anime.SeasonNameYear.ShouldBeNull();
            anime.MappedTVDBSeasons.ShouldBeNull();
            anime.Studios.ShouldBeNull();
            anime.Relations.ShouldBeNull();
            anime.AltTitles.ShouldBeNull();
        }

        [Fact]
        public void TestSimklAnimeRelationDefaultConstructor()
        {
            var relation = new SimklAnimeRelation();

            relation.Title.ShouldBeNull();
            relation.EnglishTitle.ShouldBeNull();
            relation.Year.ShouldBeNull();
            relation.Poster.ShouldBeNull();
            relation.Fanart.ShouldBeNull();
            relation.Logo.ShouldBeNull();
            relation.AnimeType.ShouldBeNull();
            relation.RelationType.ShouldBeNull();
            relation.IsDirect.ShouldBeNull();
            relation.IDs.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklAnimeDetailsSingleObjectReader()
            => AssertAnime(await TestUtility.DeserializeJsonAsync<SimklAnimeDetails>("Anime\\anime.json"));

        [Fact]
        public async Task TestSimklAnimeDetailsToJson()
        {
            SimklAnimeDetails? anime = await TestUtility.DeserializeJsonAsync<SimklAnimeDetails>("Anime\\anime.json");
            anime.ShouldNotBeNull();

            string json = TestUtility.SerializeObject(anime);

            json.ShouldContain("\"en_title\":\"Attack on Titan\"");
            json.ShouldContain("\"anime_type\":\"tv\"");
            json.ShouldContain("\"mapped_tvdb_seasons\":[1]");
            json.ShouldContain("\"relation_type\":\"sequel\",\"is_direct\":true");

            AssertAnime(JsonSerializer.Deserialize<SimklAnimeDetails>(json, Constants.Json.JsonOptions));
        }

        [Fact]
        public void TestSimklAnimeDetailsWithSeason()
        {
            SimklAnimeDetails? anime = JsonSerializer.Deserialize<SimklAnimeDetails>("{\"season\":2,\"anime_type\":\"music video\"}", Constants.Json.JsonOptions);

            anime.ShouldNotBeNull();
            anime.Season.ShouldBe(2U);
            anime.AnimeType.ShouldBe(SimklAnimeType.MusicVideo);
        }

        [Fact]
        public void TestSimklIDsOfAnime()
        {
            const string Json = "{\"tmdbm\":\"51482\",\"tmdbtv\":\"39218\",\"tvdbtv\":\"173271\",\"tvdbtvslug\":\"cyborg-009-2001\","
                + "\"tvdbmslug\":\"lostin-starlight\",\"traktmslug\":\"lost-in-starlight-2025\"}";

            SimklIDs? ids = JsonSerializer.Deserialize<SimklIDs>(Json, Constants.Json.JsonOptions);

            ids.ShouldNotBeNull();
            ids.TMDBMovie.ShouldBe("51482");
            ids.TMDBTV.ShouldBe("39218");
            ids.TVDBTV.ShouldBe("173271");
            ids.TVDBTVSlug.ShouldBe("cyborg-009-2001");
            ids.TVDBMovieSlug.ShouldBe("lostin-starlight");
            ids.TraktMovieSlug.ShouldBe("lost-in-starlight-2025");
            TestUtility.SerializeObject(ids).ShouldBe(Json);
        }

        private static void AssertAnime(SimklAnimeDetails? anime)
        {
            anime.ShouldNotBeNull();
            anime.Title.ShouldBe("Shingeki no Kyojin");
            anime.EnglishTitle.ShouldBe("Attack on Titan");
            anime.Year.ShouldBe(2013);
            anime.Type.ShouldBe(SimklItemType.Anime);
            anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            anime.Season.ShouldBeNull();
            anime.SeasonNameYear.ShouldBe("Spring 2013");
            anime.YearStartEnd.ShouldBe("2013 - 2013");
            anime.MappedTVDBSeasons.ShouldBe([1]);

            anime.IDs.ShouldNotBeNull();
            anime.IDs.Simkl.ShouldBe(39687U);
            anime.IDs.Slug.ShouldBe("shingeki-no-kyojin");
            anime.IDs.AniDB.ShouldBe("9541");
            anime.IDs.MAL.ShouldBe("16498");
            anime.IDs.IMDB.ShouldBe("tt2560140");
            anime.IDs.AniList.ShouldBe("16498");
            anime.IDs.Kitsu.ShouldBe("7442");
            anime.IDs.TMDB.ShouldBe("1429");
            anime.IDs.TVDB.ShouldBe("267440");
            anime.IDs.TVDBSlug.ShouldBe("attack-on-titan");
            anime.IDs.TraktSlug.ShouldBe("attack-on-titan");

            anime.AltTitles.ShouldNotBeNull();
            anime.AltTitles.Count.ShouldBe(2);
            anime.AltTitles[0].Name.ShouldBe("進撃の巨人");
            anime.AltTitles[0].LanguageCode.ShouldBe(25);
            anime.AltTitles[0].Type.ShouldBe("official");

            anime.Studios.ShouldNotBeNull();
            SimklStudio studio = anime.Studios.ShouldHaveSingleItem();
            studio.ID.ShouldBe(724U);
            studio.Name.ShouldBe("Wit Studio");

            anime.Rank.ShouldBe(116U);
            anime.DropRate.ShouldBe("0.8%");
            anime.Poster.ShouldBe("23/23563e7856a42e5");
            anime.Fanart.ShouldBe("23/23575f8af8a01be");
            anime.Logo.ShouldBe("21/211130039695ed542b");
            anime.FirstAired.ShouldBe(TestUtility.ParseUTCDateTime("2013-04-06T15:30:00Z"));
            anime.LastAired.ShouldBe(TestUtility.ParseUTCDateTime("2013-09-27T15:30:00Z"));
            anime.Airs.ShouldNotBeNull();
            anime.Airs.Day.ShouldBe("Saturday");
            anime.Airs.Time.ShouldBe("12:30 AM");
            anime.Airs.Timezone.ShouldBe("Asia/Tokyo");
            anime.Runtime.ShouldBe(25U);
            anime.Certification.ShouldBe("R");
            anime.Overview.ShouldNotBeNull();
            anime.Overview.ShouldStartWith("Several hundred years ago");
            anime.Genres.ShouldBe(["Action", "Adventure", "Drama", "Fantasy", "Gore", "Horror", "Military", "Shounen"]);
            anime.Country.ShouldBe("JP");
            anime.OriginalLanguage.ShouldBe("ja");
            anime.TotalEpisodes.ShouldBe(25U);
            anime.Status.ShouldBe("ended");
            anime.StatusAdditional.ShouldBeNull();
            anime.Network.ShouldBe("NHK");

            anime.Ratings.ShouldNotBeNull();
            anime.Ratings.Simkl.ShouldNotBeNull();
            anime.Ratings.Simkl.Rating.ShouldBe(8.7f);
            anime.Ratings.Simkl.Votes.ShouldBe(16101U);
            anime.Ratings.MAL.ShouldNotBeNull();
            anime.Ratings.MAL.Rating.ShouldBe(8.6f);
            anime.Ratings.MAL.Votes.ShouldBe(3136955U);
            anime.Ratings.MAL.Rank.ShouldBe(129U);

            anime.Trailers.ShouldNotBeNull();
            anime.Trailers.Count.ShouldBe(2);
            anime.Trailers[0].YouTubeID.ShouldBe("v5_10A9lyXQ");
            anime.Trailers[0].Type.ShouldBe(SimklTrailerType.Featurette);

            anime.UsersStats.ShouldNotBeNull();
            anime.UsersStats.Watching.ShouldBe(27692U);
            anime.UsersStats.Total.ShouldBe(99556U);

            anime.UsersRecommendations.ShouldNotBeNull();
            SimklRelatedItem recommendation = anime.UsersRecommendations.ShouldHaveSingleItem();
            recommendation.Title.ShouldBe("Koutetsujou no Kabaneri");
            recommendation.EnglishTitle.ShouldBe("Kabaneri of the Iron Fortress");
            recommendation.Type.ShouldBe(SimklMediaType.Anime);
            recommendation.AnimeType.ShouldBe(SimklAnimeType.TV);
            recommendation.UsersPercent.ShouldBe("15%");
            recommendation.UsersCount.ShouldBe(109U);

            anime.Relations.ShouldNotBeNull();
            anime.Relations.Count.ShouldBe(2);
            SimklAnimeRelation relation = anime.Relations[0];
            relation.Title.ShouldBe("Shingeki no Kyojin Season 2");
            relation.EnglishTitle.ShouldBe("Attack on Titan Season 2");
            relation.Year.ShouldBe(2017);
            relation.Poster.ShouldBe("70/7098975f8b45ba7bc");
            relation.Fanart.ShouldBe("11/11422118eba2682553");
            relation.Logo.ShouldBeNull();
            relation.AnimeType.ShouldBe(SimklAnimeType.TV);
            relation.RelationType.ShouldBe("sequel");
            relation.IsDirect.ShouldBe(true);
            relation.IDs.ShouldNotBeNull();
            relation.IDs.Simkl.ShouldBe(439744U);
            anime.Relations[1].AnimeType.ShouldBe(SimklAnimeType.Movie);
            anime.Relations[1].RelationType.ShouldBe("summary");

            anime.Similar.ShouldNotBeNull();
            SimklRelatedItem similar = anime.Similar.ShouldHaveSingleItem();
            similar.EnglishTitle.ShouldBe("Fullmetal Alchemist");
            similar.AnimeType.ShouldBe(SimklAnimeType.TV);

            anime.Franchises.ShouldNotBeNull();
            anime.Franchises.ShouldBeEmpty();
        }
    }
}
