using System.Globalization;
using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.RedirectModule
{
    public sealed class ResolveTests
    {
        [Theory]
        [InlineData(SimklRedirectTarget.Simkl, "redirect?to=simkl&imdb=tt0944947", "https://simkl.com/tv/17465/game-of-thrones", 17465U, SimklMediaType.TV, null, null)]
        [InlineData(SimklRedirectTarget.Simkl, "redirect?to=simkl&tmdb=1399&type=tv&season=1&episode=3", "https://simkl.com/tv/17465/game-of-thrones/season-1/episode-3/", 17465U, SimklMediaType.TV, 1U, 3U)]
        [InlineData(SimklRedirectTarget.Simkl, "redirect?to=simkl&title=Inception&year=2010&type=movie", "https://simkl.com/movies/472214/inception", 472214U, SimklMediaType.Movie, null, null)]
        [InlineData(SimklRedirectTarget.Simkl, "redirect?to=simkl&mal=11757", "https://simkl.com/anime/37226/sword-art-online", 37226U, SimklMediaType.Anime, null, null)]
        [InlineData(SimklRedirectTarget.Trailer, "redirect?to=trailer&imdb=tt0944947", "https://simkl.com/tv/17465/game-of-thrones/trailer", 17465U, SimklMediaType.TV, null, null)]
        [InlineData(SimklRedirectTarget.Simkl, "redirect?to=simkl&imdb=tt9999999999", "https://simkl.com/", null, null, null, null)]
        [InlineData(SimklRedirectTarget.Simkl, "redirect?to=simkl&title=Unknown", "https://simkl.com/search/?type=tv&q=Unknown", null, null, null, null)]
        [InlineData(SimklRedirectTarget.Twitter, "redirect?to=twitter&imdb=tt0944947", "https://twitter.com/intent/tweet?text=Game%20of%20Thrones&url=https%3A%2F%2Fsimkl.com%2Ftv%2F17465%2Fgame-of-thrones", null, null, null, null)]
        public async Task TestResolve(SimklRedirectTarget target, string requestUri, string location, uint? expectedSimklID, SimklMediaType? expectedType,
            uint? expectedSeason, uint? expectedEpisode)
        {
            SimklClient client = ModuleTestUtility.GetClient(requestUri, _ => CreateRedirectResponse(HttpStatusCode.MovedPermanently, location));

            SimklRedirectParameters parameters = CreateParameters(requestUri);
            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(parameters, target, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.StatusCode.ShouldBe(HttpStatusCode.MovedPermanently);
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe(location);
            response.Content.SimklID.ShouldBe(expectedSimklID);
            response.Content.Type.ShouldBe(expectedType);
            response.Content.Season.ShouldBe(expectedSeason);
            response.Content.Episode.ShouldBe(expectedEpisode);
        }

        [Fact]
        public async Task TestResolveWithAllParameters()
        {
            const string RequestUri = "redirect?to=simkl&simkl=17465&imdb=tt0944947&tmdb=1399&tvdb=121361&mal=1&anidb=2&anilist=3&kitsu=4"
                + "&livechart=5&anisearch=6&animeplanet=game-of-thrones&crunchyroll=game-of-thrones&netflix=70210890&hulu=752375"
                + "&title=Game%20of%20Thrones&year=2011&type=tv&season=1&episode=3&ep_title=Lord%20Snow";

            const string Location = "https://simkl.com/tv/17465/game-of-thrones/season-1/episode-3/";

            SimklClient client = ModuleTestUtility.GetClient(RequestUri, _ => CreateRedirectResponse(HttpStatusCode.MovedPermanently, Location));

            var parameters = new SimklRedirectParameters
            {
                SimklID = 17465,
                IMDBID = "tt0944947",
                TMDBID = 1399,
                TVDBID = "121361",
                MALID = 1,
                AniDBID = 2,
                AniListID = 3,
                KitsuID = 4,
                LiveChartID = 5,
                AniSearchID = 6,
                AnimePlanetID = "game-of-thrones",
                CrunchyrollID = "game-of-thrones",
                NetflixID = 70210890,
                HuluID = 752375,
                Title = "Game of Thrones",
                Year = 2011,
                Type = SimklRedirectItemType.TV,
                Season = 1,
                Episode = 3,
                EpisodeTitle = "Lord Snow"
            };

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(parameters, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe(Location);
            response.Content.SimklID.ShouldBe(17465U);
            response.Content.Type.ShouldBe(SimklMediaType.TV);
            response.Content.Season.ShouldBe(1U);
            response.Content.Episode.ShouldBe(3U);
        }

        [Fact]
        public async Task TestResolveWithFoundStatusCode()
        {
            const string Location = "https://simkl.com/oauth/authorize?response_type=watched&client_id=&redirect_uri=L3JlZGlyZWN0";

            SimklClient client = ModuleTestUtility.GetClient("redirect?to=watched&imdb=tt0944947", _ => CreateRedirectResponse(HttpStatusCode.Found, Location));

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(new SimklRedirectParameters { IMDBID = "tt0944947" },
                SimklRedirectTarget.Watched, TestContext.Current.CancellationToken);

            response.StatusCode.ShouldBe(HttpStatusCode.Found);
            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe(Location);
            response.Content.SimklID.ShouldBeNull();
            response.Content.Type.ShouldBeNull();
        }

        [Fact]
        public async Task TestResolveWithRelativeLocation()
        {
            SimklClient client = ModuleTestUtility.GetClient("redirect?to=simkl&simkl=17465", _ =>
            {
                var response = new HttpResponseMessage(HttpStatusCode.MovedPermanently);
                response.Headers.Location = new Uri("/search/?q=x", UriKind.Relative);
                return response;
            });

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(new SimklRedirectParameters { SimklID = 17465 },
                cancellationToken: TestContext.Current.CancellationToken);

            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe("https://api.simkl.com/search/?q=x");
            response.Content.SimklID.ShouldBeNull();
        }

        // A response, which a custom handler returns without its request, resolves a relative location against the API.
        [Fact]
        public async Task TestResolveWithRelativeLocationWithoutRequestMessage()
        {
            SimklClient client = ModuleTestUtility.GetClientWithoutRequestMessage(() =>
            {
                var response = new HttpResponseMessage(HttpStatusCode.Found);
                response.Headers.Location = new Uri("/movies/472214/inception", UriKind.Relative);
                return response;
            });

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(new SimklRedirectParameters { IMDBID = "tt1375666" },
                cancellationToken: TestContext.Current.CancellationToken);

            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe("https://api.simkl.com/movies/472214/inception");
            response.Content.SimklID.ShouldBe(472214U);
            response.Content.Type.ShouldBe(SimklMediaType.Movie);
        }

        [Fact]
        public async Task TestResolveWithSpacesInLocation()
        {
            // A location with unescaped spaces and surrounding whitespace, as Simkl sends for a title search.
            SimklClient client = ModuleTestUtility.GetClient("redirect?to=simkl&title=the+office", _ =>
            {
                var response = new HttpResponseMessage(HttpStatusCode.Found);
                response.Headers.TryAddWithoutValidation("Location", " https://simkl.com/search/?type=all&q=the office ");
                return response;
            });

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(new SimklRedirectParameters { Title = "the office" },
                cancellationToken: TestContext.Current.CancellationToken);

            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe("https://simkl.com/search/?type=all&q=the%20office");
            response.Content.SimklID.ShouldBeNull();
        }

        [Fact]
        public async Task TestResolveWithFollowedRedirect()
        {
            const string Location = "https://simkl.com/movies/472214/inception";

            // A custom HTTP client, which follows the redirect, changes the URI of the request to the target, like HttpClientHandler does.
            SimklClient client = ModuleTestUtility.GetClient("redirect?to=simkl&imdb=tt1375666", request =>
            {
                request.RequestUri = new Uri(Location);
                return new HttpResponseMessage(HttpStatusCode.OK) { RequestMessage = request };
            });

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(new SimklRedirectParameters { IMDBID = "tt1375666" },
                cancellationToken: TestContext.Current.CancellationToken);

            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Url.ShouldBe(Location);
            response.Content.SimklID.ShouldBe(472214U);
            response.Content.Type.ShouldBe(SimklMediaType.Movie);
        }

        [Fact]
        public async Task TestResolveWithoutLocation()
        {
            SimklClient client = ModuleTestUtility.GetClient("redirect?to=simkl&simkl=17465", HttpStatusCode.OK);

            SimklResponse<SimklRedirect> response = await client.Redirect.ResolveAsync(new SimklRedirectParameters { SimklID = 17465 },
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
            response.Content.ShouldBeNull();
        }

        [Fact]
        public async Task TestResolveThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetClient("redirect?to=simkl&simkl=17465", HttpStatusCode.PreconditionFailed);

            await Should.ThrowAsync<SimklApiClientIDFailedException>(()
                => client.Redirect.ResolveAsync(new SimklRedirectParameters { SimklID = 17465 }, cancellationToken: TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TestResolveThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetClient("redirect?to=simkl&simkl=17465", HttpStatusCode.MovedPermanently);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<ArgumentNullException>(() => client.Redirect.ResolveAsync(null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentException>(() => client.Redirect.ResolveAsync(new SimklRedirectParameters(), cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(()
                => client.Redirect.ResolveAsync(new SimklRedirectParameters { SimklID = 17465, Season = 0, Episode = 5 }, cancellationToken: cancellationToken));

            await Should.ThrowAsync<ArgumentException>(()
                => client.Redirect.ResolveAsync(new SimklRedirectParameters { Title = " ", Year = 2010, Type = SimklRedirectItemType.Movie }, cancellationToken: cancellationToken));

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Redirect.ResolveAsync(new SimklRedirectParameters { SimklID = 17465 }, SimklRedirectTarget.Unspecified, cancellationToken));
        }

        private static HttpResponseMessage CreateRedirectResponse(HttpStatusCode statusCode, string location)
        {
            var response = new HttpResponseMessage(statusCode);
            response.Headers.Location = new Uri(location);
            return response;
        }

        private static SimklRedirectParameters CreateParameters(string requestUri)
        {
            var parameters = new SimklRedirectParameters();

            foreach (string query in requestUri.Substring(requestUri.IndexOf('?') + 1).Split('&'))
            {
                string[] parts = query.Split('=');
                string value = Uri.UnescapeDataString(parts[1]);

                switch (parts[0])
                {
                    case "imdb": parameters.IMDBID = value; break;
                    case "tmdb": parameters.TMDBID = uint.Parse(value, CultureInfo.InvariantCulture); break;
                    case "mal": parameters.MALID = uint.Parse(value, CultureInfo.InvariantCulture); break;
                    case "title": parameters.Title = value; break;
                    case "year": parameters.Year = uint.Parse(value, CultureInfo.InvariantCulture); break;
                    case "type": parameters.Type = value.ToSimklRedirectItemType(); break;
                    case "season": parameters.Season = uint.Parse(value, CultureInfo.InvariantCulture); break;
                    case "episode": parameters.Episode = uint.Parse(value, CultureInfo.InvariantCulture); break;
                }
            }

            return parameters;
        }
    }
}
