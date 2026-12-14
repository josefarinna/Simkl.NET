#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Calendar
{
    public sealed class CalendarGetRequestsTests
    {
        [Theory]
        [InlineData(SimklCalendarType.TV, "calendar/v2/tv.json")]
        [InlineData(SimklCalendarType.Anime, "calendar/v2/anime.json")]
        [InlineData(SimklCalendarType.MovieReleases, "calendar/v2/movie_release.json")]
        public void TestCalendarGetRequestHasValidURIPath(SimklCalendarType type, string expectedURIPath)
        {
            var request = new CalendarGetRequest { Type = type };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(SimklCalendarType.TV, 2026U, 5U, "calendar/v2/2026/5/tv.json")]
        [InlineData(SimklCalendarType.Anime, 2024U, 7U, "calendar/v2/2024/7/anime.json")]
        [InlineData(SimklCalendarType.MovieReleases, 2026U, 12U, "calendar/v2/2026/12/movie_release.json")]
        public void TestCalendarMonthGetRequestHasValidURIPath(SimklCalendarType type, uint year, uint month, string expectedURIPath)
        {
            var request = new CalendarMonthGetRequest { Type = type, Year = year, Month = month };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestCalendarGetRequestsAreDataGetRequestsWithoutOAuth()
        {
            RequestBase[] requests =
            [
                new CalendarGetRequest { Type = SimklCalendarType.TV },
                new CalendarMonthGetRequest { Type = SimklCalendarType.TV, Year = 2026, Month = 12 }
            ];

            foreach (RequestBase request in requests)
            {
                request.Method.ShouldBe(HttpMethod.Get);
                request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
                request.IsDataRequest.ShouldBeTrue();
            }
        }

        [Fact]
        public void TestCalendarGetRequestsThrowRequestValidationException()
        {
            Should.Throw<SimklRequestValidationException>(() => new CalendarGetRequest { Type = SimklCalendarType.Unspecified }.Validate());

            Should.Throw<SimklRequestValidationException>(()
                => new CalendarMonthGetRequest { Type = SimklCalendarType.Unspecified, Year = 2026, Month = 12 }.Validate());

            Should.Throw<SimklRequestValidationException>(()
                => new CalendarMonthGetRequest { Type = SimklCalendarType.TV, Year = 0, Month = 12 }.Validate());

            Should.Throw<SimklRequestValidationException>(()
                => new CalendarMonthGetRequest { Type = SimklCalendarType.TV, Year = 2026, Month = 0 }.Validate());
        }
    }
}
