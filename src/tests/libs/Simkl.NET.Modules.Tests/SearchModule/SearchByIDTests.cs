namespace SimklNET.SearchModule
{
    public sealed class SearchByIDTests
    {
        [Fact]
        public async Task TestSearchByID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\search_id.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/id?mal=20", responseContent);

            SimklListResponse<SimklSearchIDResult> response = await client.Search.SearchByIDAsync(new SimklSearchIDParameters { MALID = 20 },
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);

            response[0].Type.ShouldBe(SimklMediaType.Anime);
            response[0].Title.ShouldBe("Naruto");
            response[0].IDs.ShouldNotBeNull();
            response[0].IDs!.Simkl.ShouldBe(39508U);
            response[1].Type.ShouldBe(SimklMediaType.Movie);
        }

        [Fact]
        public async Task TestSearchByIDWithAllParameters()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\search_id.json");

            const string RequestUri = "search/id?simkl=1&imdb=tt2&tmdb=3&type=show&tvdb=4&mal=5&anidb=6&anilist=7&kitsu=8&livechart=9&anisearch=10"
                + "&animeplanet=one-piece&ann=11&crunchyroll=GYQ4MW246&netflix=12&hulu=13&traktslug=dexter&letterboxd=inception&mdl=mdl-1"
                + "&title=Dexter&year=2006";

            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, responseContent);

            var parameters = new SimklSearchIDParameters
            {
                SimklID = 1,
                IMDBID = "tt2",
                TMDBID = 3,
                Type = SimklSearchIDType.Show,
                TVDBID = "4",
                MALID = 5,
                AniDBID = 6,
                AniListID = 7,
                KitsuID = 8,
                LiveChartID = 9,
                AniSearchID = 10,
                AnimePlanetID = "one-piece",
                AnimeNewsNetworkID = 11,
                CrunchyrollID = "GYQ4MW246",
                NetflixID = 12,
                HuluID = 13,
                TraktSlug = "dexter",
                LetterboxdID = "inception",
                MyDramaListID = "mdl-1",
                Title = "Dexter",
                Year = 2006
            };

            SimklListResponse<SimklSearchIDResult> response = await client.Search.SearchByIDAsync(parameters, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestSearchByIDWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/id?title=Naruto", responseContent);

            SimklListResponse<SimklSearchIDResult> response = await client.Search.SearchByIDAsync(new SimklSearchIDParameters { Title = "Naruto" },
                TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestSearchByIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("search/id");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<ArgumentNullException>(() => client.Search.SearchByIDAsync(null!, cancellationToken));
            await Should.ThrowAsync<ArgumentException>(() => client.Search.SearchByIDAsync(new SimklSearchIDParameters(), cancellationToken));
            await Should.ThrowAsync<ArgumentException>(()
                => client.Search.SearchByIDAsync(new SimklSearchIDParameters { Type = SimklSearchIDType.Movie, Year = 2010 }, cancellationToken));
        }
    }
}
