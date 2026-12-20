namespace SimklNET.SearchModule
{
    public sealed class SearchByFileTests
    {
        private const string SearchFileUri = "search/file";

        [Theory]
        [InlineData("Search\\search_file_episode.json", SimklSearchFileType.Episode)]
        [InlineData("Search\\search_file_movie.json", SimklSearchFileType.Movie)]
        public async Task TestSearchByFile(string responseFile, SimklSearchFileType expectedType)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync(responseFile);

            SimklClient client = ModuleTestUtility.GetOAuthClient(SearchFileUri, responseContent);

            SimklResponse<SimklSearchFileResult> response = await client.Search.SearchByFileAsync(
                new SimklSearchFilePost { File = "Dexter.S01E02.720p.HDTV.mkv" }, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Type.ShouldBe(expectedType);

            if (expectedType == SimklSearchFileType.Episode)
            {
                response.Content.Show.ShouldNotBeNull();
                response.Content.Show.Title.ShouldBe("Dexter");
                response.Content.Episode.ShouldNotBeNull();
                response.Content.Episode.Season.ShouldBe(1U);
                response.Content.Episode.Number.ShouldBe(2U);
            }
            else
            {
                response.Content.Movie.ShouldNotBeNull();
                response.Content.Movie.Title.ShouldBe("Inception");
            }
        }

        [Fact]
        public async Task TestSearchByFileSendsPost()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\search_file_movie.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(SearchFileUri);
            ModuleTestUtility.AddMockExpectationResponse(client, SearchFileUri, """{"file":"Movie.CD2.avi","part":2}""", responseContent);

            SimklResponse<SimklSearchFileResult> response = await client.Search.SearchByFileAsync(
                new SimklSearchFilePost { File = "Movie.CD2.avi", Part = 2 }, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
        }

        [Theory]
        [InlineData("Search\\empty_array.json")]
        [InlineData("Search\\null.json")]
        public async Task TestSearchByFileWithoutMatch(string responseFile)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync(responseFile);

            SimklClient client = ModuleTestUtility.GetOAuthClient(SearchFileUri, responseContent);

            SimklResponse<SimklSearchFileResult> response = await client.Search.SearchByFileAsync(
                new SimklSearchFilePost { File = "unknown.mkv" }, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
            response.Content.ShouldBeNull();
        }

        [Fact]
        public async Task TestSearchByFileThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(SearchFileUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Search.SearchByFileAsync(null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Search.SearchByFileAsync(new SimklSearchFilePost(), cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.Search.SearchByFileAsync(new SimklSearchFilePost { File = "a.mkv", Part = 0 }, cancellationToken));
        }
    }
}
