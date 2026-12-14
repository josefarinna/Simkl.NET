#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Trending
{
    public sealed class TrendingGetRequestsTests
    {
        [Theory]
        [InlineData(SimklTrendingPeriod.Today, SimklTrendingSize.Top100, "discover/trending/today_100.json")]
        [InlineData(SimklTrendingPeriod.Week, SimklTrendingSize.Top500, "discover/trending/week_500.json")]
        [InlineData(SimklTrendingPeriod.Month, SimklTrendingSize.Top100, "discover/trending/month_100.json")]
        public void TestTrendingGetRequestHasValidURIPath(SimklTrendingPeriod period, SimklTrendingSize size, string expectedURIPath)
        {
            var request = new TrendingGetRequest { Period = period, Size = size };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(SimklMediaType.Movie, SimklTrendingPeriod.Today, SimklTrendingSize.Top100, "discover/trending/movies/today_100.json")]
        [InlineData(SimklMediaType.TV, SimklTrendingPeriod.Week, SimklTrendingSize.Top500, "discover/trending/tv/week_500.json")]
        [InlineData(SimklMediaType.Anime, SimklTrendingPeriod.Month, SimklTrendingSize.Top100, "discover/trending/anime/month_100.json")]
        public void TestTrendingItemsGetRequestHasValidURIPath(SimklMediaType type, SimklTrendingPeriod period, SimklTrendingSize size, string expectedURIPath)
        {
            var request = new TrendingItemsGetRequest { Type = type, Period = period, Size = size };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(SimklMediaType.Movie, "discover/trending/movies/genre/index.json")]
        [InlineData(SimklMediaType.TV, "discover/trending/tv/genre/index.json")]
        [InlineData(SimklMediaType.Anime, "discover/trending/anime/genre/index.json")]
        public void TestTrendingGenresGetRequestHasValidURIPath(SimklMediaType type, string expectedURIPath)
        {
            var request = new TrendingGenresGetRequest { Type = type };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(SimklMediaType.Movie, "science-fiction", "discover/trending/movies/genre/science-fiction_month_500.json")]
        [InlineData(SimklMediaType.Anime, "sci-fi", "discover/trending/anime/genre/sci-fi_month_500.json")]
        public void TestTrendingGenreItemsGetRequestHasValidURIPath(SimklMediaType type, string genre, string expectedURIPath)
        {
            var request = new TrendingGenreItemsGetRequest { Type = type, Genre = genre };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(SimklTrendingSize.Top100, "discover/dvd/releases_100.json")]
        [InlineData(SimklTrendingSize.Top500, "discover/dvd/releases_500.json")]
        public void TestTrendingDVDReleasesGetRequestHasValidURIPath(SimklTrendingSize size, string expectedURIPath)
        {
            var request = new TrendingDVDReleasesGetRequest { Size = size };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestTrendingGetRequestsAreDataGetRequestsWithoutOAuth()
        {
            RequestBase[] requests =
            [
                new TrendingGetRequest { Period = SimklTrendingPeriod.Today, Size = SimklTrendingSize.Top100 },
                new TrendingItemsGetRequest { Type = SimklMediaType.TV, Period = SimklTrendingPeriod.Today, Size = SimklTrendingSize.Top100 },
                new TrendingGenresGetRequest { Type = SimklMediaType.TV },
                new TrendingGenreItemsGetRequest { Type = SimklMediaType.TV, Genre = "drama" },
                new TrendingDVDReleasesGetRequest { Size = SimklTrendingSize.Top100 }
            ];

            foreach (RequestBase request in requests)
            {
                request.Method.ShouldBe(HttpMethod.Get);
                request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
                request.IsDataRequest.ShouldBeTrue();
            }
        }

        [Fact]
        public void TestTrendingGetRequestsThrowRequestValidationException()
        {
            Should.Throw<SimklRequestValidationException>(()
                => new TrendingGetRequest { Period = SimklTrendingPeriod.Unspecified, Size = SimklTrendingSize.Top100 }.Validate());

            Should.Throw<SimklRequestValidationException>(()
                => new TrendingGetRequest { Period = SimklTrendingPeriod.Today, Size = SimklTrendingSize.Unspecified }.Validate());

            Should.Throw<SimklRequestValidationException>(()
                => new TrendingItemsGetRequest { Type = SimklMediaType.Unspecified, Period = SimklTrendingPeriod.Today, Size = SimklTrendingSize.Top100 }.Validate());

            Should.Throw<SimklRequestValidationException>(() => new TrendingGenresGetRequest { Type = SimklMediaType.Unspecified }.Validate());

            Should.Throw<SimklRequestValidationException>(() => new TrendingGenreItemsGetRequest { Type = SimklMediaType.TV, Genre = "" }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new TrendingGenreItemsGetRequest { Type = SimklMediaType.TV, Genre = "science fiction" }.Validate());

            Should.Throw<SimklRequestValidationException>(() => new TrendingDVDReleasesGetRequest { Size = SimklTrendingSize.Unspecified }.Validate());
        }
    }
}
