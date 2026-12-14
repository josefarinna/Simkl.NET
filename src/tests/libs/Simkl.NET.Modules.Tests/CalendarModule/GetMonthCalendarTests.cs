using System.Net;

namespace SimklNET.CalendarModule
{
    public sealed class GetMonthCalendarTests
    {
        [Theory]
        [InlineData(SimklCalendarType.TV, 2026U, 12U, "calendar/v2/2026/12/tv.json")]
        [InlineData(SimklCalendarType.TV, 2026U, 5U, "calendar/v2/2026/5/tv.json")]
        public async Task TestGetMonthCalendar(SimklCalendarType type, uint year, uint month, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Calendar\\tv.json");

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklResponse<SimklCalendar> response = await client.Calendar.GetMonthCalendarAsync(type, year, month, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Calendar.ShouldNotBeNull();
            response.Content.Calendar.Count.ShouldBe(3);
            response.Content.Calendar[1].FinaleType.ShouldBe(SimklFinaleType.SeasonFinale);
            response.Content.Metadata.ShouldNotBeNull();
            response.Content.Metadata.Count.ShouldBe(3);
        }

        [Fact]
        public async Task TestGetMonthCalendarThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("calendar/v2/2020/1/tv.json", HttpStatusCode.NotFound);

            await Should.ThrowAsync<SimklApiNotFoundException>(()
                => client.Calendar.GetMonthCalendarAsync(SimklCalendarType.TV, 2020, 1, TestContext.Current.CancellationToken));
        }

        [Theory]
        [InlineData(0U)]
        [InlineData(13U)]
        public async Task TestGetMonthCalendarThrowsArgumentOutOfRangeException(uint month)
        {
            SimklClient client = ModuleTestUtility.GetDataClient("calendar/v2/2026/12/tv.json", "{}");

            await Should.ThrowAsync<ArgumentOutOfRangeException>(()
                => client.Calendar.GetMonthCalendarAsync(SimklCalendarType.TV, 2026, month, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TestGetMonthCalendarThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("calendar/v2/2026/12/tv.json", "{}");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Calendar.GetMonthCalendarAsync(SimklCalendarType.Unspecified, 2026, 12, TestContext.Current.CancellationToken));

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Calendar.GetMonthCalendarAsync(SimklCalendarType.TV, 0, 12, TestContext.Current.CancellationToken));
        }
    }
}
