namespace SimklNET.CalendarModule
{
    public sealed class GetCalendarTests
    {
        [Theory]
        [InlineData(SimklCalendarType.TV, "Calendar\\tv.json", "calendar/v2/tv.json", 3)]
        [InlineData(SimklCalendarType.Anime, "Calendar\\anime.json", "calendar/v2/anime.json", 1)]
        [InlineData(SimklCalendarType.MovieReleases, "Calendar\\movies.json", "calendar/v2/movie_release.json", 1)]
        public async Task TestGetCalendar(SimklCalendarType type, string jsonFile, string requestUri, int expectedCount)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync(jsonFile);

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklResponse<SimklCalendar> response = await client.Calendar.GetCalendarAsync(type, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Calendar.ShouldNotBeNull();
            response.Content.Calendar.Count.ShouldBe(expectedCount);
            response.Content.Metadata.ShouldNotBeNull();

            foreach (SimklCalendarEntry entry in response.Content.Calendar)
                response.Content.GetItem(entry).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestGetCalendarThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("calendar/v2/tv.json", "{}");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Calendar.GetCalendarAsync(SimklCalendarType.Unspecified, TestContext.Current.CancellationToken));
        }
    }
}
