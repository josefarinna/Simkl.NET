namespace SimklNET.MoviesModule
{
    public sealed class GetMovieTests
    {
        private const uint MovieID = 53536;
        private const string GetMovieUri = "movies/53536";

        [Fact]
        public async Task TestGetMovieWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Movies\\movie.json");

            SimklClient client = ModuleTestUtility.GetClient(GetMovieUri, responseContent);

            SimklResponse<SimklMovieDetails> response = await client.Movies.GetMovieAsync(MovieID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Title.ShouldBe("Terminator 3: Rise of the Machines");
            response.Content.IDs.ShouldNotBeNull();
            response.Content.IDs.Simkl.ShouldBe(MovieID);
            response.Content.ReleaseDates.ShouldNotBeNull();
            response.Content.ReleaseDates.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetMovieWithIDWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Movies\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetClient(GetMovieUri, responseContent);

            SimklResponse<SimklMovieDetails> response = await client.Movies.GetMovieAsync(MovieID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
            response.Content.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetMovieWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetMovieUri);

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Movies.GetMovieAsync(0, TestContext.Current.CancellationToken));
        }
    }
}
