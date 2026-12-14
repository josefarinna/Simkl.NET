using System.Net;

namespace SimklNET.TrendingModule
{
    public sealed class GetTrendingByGenreTests
    {
        [Theory]
        [InlineData(SimklMediaType.Movie, "science-fiction", "discover/trending/movies/genre/science-fiction_month_500.json")]
        public async Task TestGetTrendingByGenre(SimklMediaType type, string genre, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Trending\\movies.json");

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklListResponse<SimklCatalogItem> response = await client.Trending.GetTrendingByGenreAsync(type, genre, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].Title.ShouldBe("Queen at Sea");
            response[1].Title.ShouldBe("Bad Day");
        }

        [Fact]
        public async Task TestGetTrendingByGenreThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("discover/trending/anime/genre/science-fiction_month_500.json", HttpStatusCode.NotFound);

            await Should.ThrowAsync<SimklApiNotFoundException>(()
                => client.Trending.GetTrendingByGenreAsync(SimklMediaType.Anime, "science-fiction", TestContext.Current.CancellationToken));
        }

        [Theory]
        [InlineData(SimklMediaType.Unspecified, "drama")]
        [InlineData(SimklMediaType.TV, null)]
        [InlineData(SimklMediaType.TV, "")]
        [InlineData(SimklMediaType.TV, " ")]
        [InlineData(SimklMediaType.TV, "science fiction")]
        public async Task TestGetTrendingByGenreThrowsArgumentException(SimklMediaType type, string? genre)
        {
            SimklClient client = ModuleTestUtility.GetDataClient("discover/trending/tv/genre/drama_month_500.json", "[]");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetTrendingByGenreAsync(type, genre!, TestContext.Current.CancellationToken));
        }
    }
}
