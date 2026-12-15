namespace SimklNET.SearchModule
{
    public sealed class GetRandomTests
    {
        [Fact]
        public async Task TestGetRandom()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\random.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/random?limit=1", responseContent);

            SimklListResponse<SimklRandomItem> response = await client.Search.GetRandomAsync(cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].SimklID.ShouldBe(26883U);
            response[0].NetflixID.ShouldBe("70267582");
        }

        [Fact]
        public async Task TestGetRandomWithAllParameters()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\random.json");

            const string RequestUri = "search/random?service=netflix&type=tv&genre=drama%2Ccomedy&country=us&year_from=2000&year_to=2020"
                + "&rating_from=6&rating_to=9&rank_limit=1000&limit=2";

            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, responseContent);

            var parameters = new SimklRandomParameters
            {
                Service = SimklRandomService.Netflix,
                Type = SimklMediaType.TV,
                Genres = ["drama", " ", "comedy"],
                Country = "us",
                YearFrom = 2000,
                YearTo = 2020,
                RatingFrom = 6,
                RatingTo = 9,
                RankLimit = 1000
            };

            SimklListResponse<SimklRandomItem> response = await client.Search.GetRandomAsync(parameters, 2, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetRandomWithSingleItem()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\random_single.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/random?service=crunchy&limit=1", responseContent);

            SimklListResponse<SimklRandomItem> response = await client.Search.GetRandomAsync(
                new SimklRandomParameters { Service = SimklRandomService.Crunchyroll }, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(1);
            response[0].SimklID.ShouldBe(40029U);
            response[0].CrunchyrollID.ShouldBe("horizon-in-the-middle-of-nowhere");
        }

        [Fact]
        public async Task TestGetRandomWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\random_not_found.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/random?type=movie&year_from=2030&limit=1", responseContent);

            SimklListResponse<SimklRandomItem> response = await client.Search.GetRandomAsync(
                new SimklRandomParameters { Type = SimklMediaType.Movie, YearFrom = 2030 }, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestGetRandomThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("search/random?limit=1");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.Search.GetRandomAsync(limit: 0, cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.Search.GetRandomAsync(limit: 51, cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(()
                => client.Search.GetRandomAsync(new SimklRandomParameters { RatingFrom = 11 }, cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(()
                => client.Search.GetRandomAsync(new SimklRandomParameters { RatingTo = 11 }, cancellationToken: cancellationToken));
        }
    }
}
