using System.Text.Json;

namespace SimklNET.Json.Movies
{
    public sealed class SimklMovieDetailsTests
    {
        [Fact]
        public void TestSimklMovieDetailsDefaultConstructor()
        {
            var movie = new SimklMovieDetails();

            movie.Title.ShouldBeNull();
            movie.Year.ShouldBeNull();
            movie.Type.ShouldBeNull();
            movie.IDs.ShouldBeNull();
            movie.Rank.ShouldBeNull();
            movie.DropRate.ShouldBeNull();
            movie.Poster.ShouldBeNull();
            movie.Fanart.ShouldBeNull();
            movie.Logo.ShouldBeNull();
            movie.Released.ShouldBeNull();
            movie.Runtime.ShouldBeNull();
            movie.Director.ShouldBeNull();
            movie.Certification.ShouldBeNull();
            movie.Budget.ShouldBeNull();
            movie.Revenue.ShouldBeNull();
            movie.Overview.ShouldBeNull();
            movie.Genres.ShouldBeNull();
            movie.Country.ShouldBeNull();
            movie.Language.ShouldBeNull();
            movie.OriginalLanguage.ShouldBeNull();
            movie.AltTitles.ShouldBeNull();
            movie.Ratings.ShouldBeNull();
            movie.Trailers.ShouldBeNull();
            movie.ReleaseDates.ShouldBeNull();
            movie.UsersStats.ShouldBeNull();
            movie.UsersRecommendations.ShouldBeNull();
            movie.Similar.ShouldBeNull();
            movie.Franchises.ShouldBeNull();
        }

        [Fact]
        public void TestSimklMovieReleasesDefaultConstructor()
        {
            var releases = new SimklMovieReleases();

            releases.Country.ShouldBeNull();
            releases.Releases.ShouldBeNull();

            var release = new SimklMovieRelease();

            release.Type.ShouldBeNull();
            release.ReleaseDate.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklMovieDetailsSingleObjectReader()
            => AssertMovie(await TestUtility.DeserializeJsonAsync<SimklMovieDetails>("Movies\\movie.json"));

        [Fact]
        public void TestSimklMovieDetailsOfUpcomingMovie()
        {
            const string Json = "{\"type\":\"movie\",\"revenue\":null,\"users_stats\":{\"plan_to_watch\":102,\"completed\":null,\"dropped\":1,\"total\":103}}";

            SimklMovieDetails? movie = JsonSerializer.Deserialize<SimklMovieDetails>(Json, Constants.Json.JsonOptions);

            movie.ShouldNotBeNull();
            movie.Revenue.ShouldBeNull();
            movie.Similar.ShouldBeNull();
            movie.UsersStats.ShouldNotBeNull();
            movie.UsersStats.PlanToWatch.ShouldBe(102U);
            movie.UsersStats.Completed.ShouldBeNull();
            movie.UsersStats.Total.ShouldBe(103U);
        }

        private static void AssertMovie(SimklMovieDetails? movie)
        {
            movie.ShouldNotBeNull();
            movie.Title.ShouldBe("Terminator 3: Rise of the Machines");
            movie.Year.ShouldBe(2003);
            movie.Type.ShouldBe(SimklItemType.Movie);

            movie.IDs.ShouldNotBeNull();
            movie.IDs.Simkl.ShouldBe(53536U);
            movie.IDs.Slug.ShouldBe("terminator-3-rise-of-the-machines");
            movie.IDs.TMDB.ShouldBe("296");
            movie.IDs.IMDB.ShouldBe("tt0181852");
            movie.IDs.TVDB.ShouldBe("663");
            movie.IDs.TVDBSlug.ShouldBe("terminator-3-rise-of-the-machines");
            movie.IDs.TraktSlug.ShouldBe("terminator-3-rise-of-the-machines-2003");
            movie.IDs.Letterboxd.ShouldBe("terminator-3-rise-of-the-machines");

            movie.Rank.ShouldBe(17483U);
            movie.DropRate.ShouldBe("0.1%");
            movie.Poster.ShouldBe("65/6539476cfb917cac9");
            movie.Fanart.ShouldBe("97/9787416a4064866d5");
            movie.Logo.ShouldBe("21/211156199585feae79");
            movie.Released.ShouldBe(TestUtility.ParseUTCDateTime("2003-07-02T00:00:00Z"));
            movie.Runtime.ShouldBe(109U);
            movie.Director.ShouldBe("Jonathan Mostow");
            movie.Certification.ShouldBe("R");
            movie.Budget.ShouldBe(200000000UL);
            movie.Revenue.ShouldBe(435000000UL);
            movie.Overview.ShouldNotBeNull();
            movie.Overview.ShouldStartWith("It's been 10 years since John Connor saved Earth");
            movie.Genres.ShouldBe(["Action", "Science Fiction", "Thriller"]);
            movie.Country.ShouldBe("US");
            movie.Language.ShouldBe("EN");
            movie.OriginalLanguage.ShouldBe("en");

            movie.AltTitles.ShouldNotBeNull();
            movie.AltTitles.Count.ShouldBe(2);
            movie.AltTitles[0].Name.ShouldBe("Терминатор 3: Восстание машин");
            movie.AltTitles[0].LanguageCode.ShouldBe(22);
            movie.AltTitles[0].Type.ShouldBe("official");
            movie.AltTitles[1].Name.ShouldBe("ターミネーター3");
            movie.AltTitles[1].LanguageCode.ShouldBe(25);

            movie.Ratings.ShouldNotBeNull();
            movie.Ratings.Simkl.ShouldNotBeNull();
            movie.Ratings.Simkl.Rating.ShouldBe(6.4f);
            movie.Ratings.Simkl.Votes.ShouldBe(3455U);
            movie.Ratings.IMDB.ShouldNotBeNull();
            movie.Ratings.IMDB.Rating.ShouldBe(6.3f);
            movie.Ratings.IMDB.Votes.ShouldBe(443265U);
            movie.Ratings.MAL.ShouldBeNull();

            movie.Trailers.ShouldNotBeNull();
            movie.Trailers.Count.ShouldBe(2);
            movie.Trailers[0].Name.ShouldBe("Trailer");
            movie.Trailers[0].YouTubeID.ShouldBe("zdYYI_2Tudg");
            movie.Trailers[0].Size.ShouldBe(1080U);
            movie.Trailers[0].Type.ShouldBe(SimklTrailerType.Trailer);
            movie.Trailers[1].YouTubeID.ShouldBe("qaAC2FdnyLg");
            movie.Trailers[1].Size.ShouldBeNull();

            movie.ReleaseDates.ShouldNotBeNull();
            movie.ReleaseDates.Count.ShouldBe(2);
            SimklMovieReleases france = movie.ReleaseDates[0];
            france.Country.ShouldBe("FR");
            france.Releases.ShouldNotBeNull();
            france.Releases.Count.ShouldBe(4);
            france.Releases[0].Type.ShouldBe(SimklReleaseType.Theatrical);
            france.Releases[0].ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2003-08-06T00:00:00Z"));
            france.Releases[1].Type.ShouldBe(SimklReleaseType.Digital);
            france.Releases[2].Type.ShouldBe(SimklReleaseType.Physical);
            france.Releases[3].Type.ShouldBe(SimklReleaseType.TV);
            france.Releases[3].ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-11T00:00:00Z"));
            SimklMovieReleases unitedStates = movie.ReleaseDates[1];
            unitedStates.Country.ShouldBe("US");
            unitedStates.Releases.ShouldNotBeNull();
            unitedStates.Releases.Count.ShouldBe(5);
            unitedStates.Releases[3].Type.ShouldBe(SimklReleaseType.Premiere);
            unitedStates.Releases[3].ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2003-06-30T00:00:00Z"));

            movie.UsersStats.ShouldNotBeNull();
            movie.UsersStats.Watching.ShouldBeNull();
            movie.UsersStats.PlanToWatch.ShouldBe(1304U);
            movie.UsersStats.Completed.ShouldBe(13210U);
            movie.UsersStats.Hold.ShouldBeNull();
            movie.UsersStats.Dropped.ShouldBe(20U);
            movie.UsersStats.Total.ShouldBe(14534U);

            movie.UsersRecommendations.ShouldNotBeNull();
            SimklRelatedItem recommendation = movie.UsersRecommendations.ShouldHaveSingleItem();
            recommendation.Title.ShouldBe("Terminator Salvation");
            recommendation.Year.ShouldBe(2009);
            recommendation.Poster.ShouldBe("57/571396881679278e5");
            recommendation.Fanart.ShouldBe("13/13398245187d8cf755");
            recommendation.Logo.ShouldBe("21/211158991b506ef80c");
            recommendation.Type.ShouldBe(SimklMediaType.Movie);
            recommendation.IDs.ShouldNotBeNull();
            recommendation.IDs.Simkl.ShouldBe(53866U);
            recommendation.IDs.Letterboxd.ShouldBe("terminator-salvation");

            movie.Similar.ShouldNotBeNull();
            SimklRelatedItem similar = movie.Similar.ShouldHaveSingleItem();
            similar.Title.ShouldBe("The Matrix Revolutions");
            similar.Type.ShouldBe(SimklMediaType.Movie);
            similar.IDs.ShouldNotBeNull();
            similar.IDs.Simkl.ShouldBe(53996U);

            movie.Franchises.ShouldNotBeNull();
            SimklFranchise franchise = movie.Franchises.ShouldHaveSingleItem();
            franchise.ID.ShouldBe(2751U);
            franchise.Name.ShouldBe("Terminator Franchise (Movies)");
            franchise.Slug.ShouldBe("terminator-franchise-movies");
            franchise.Description.ShouldNotBeNull();
            franchise.Description.ShortDescription.ShouldNotBeNull();
            franchise.Description.ShortDescription.ShouldStartWith("Time travel, cyborg assassins");
            franchise.Description.FullDescription.ShouldBeNull();
            franchise.Counts.ShouldNotBeNull();
            franchise.Counts.Items.ShouldBe(6U);
            franchise.Counts.Likes.ShouldBe(50U);
            franchise.Counts.Followers.ShouldBe(71U);
            franchise.TopItems.ShouldNotBeNull();
            SimklRelatedItem topItem = franchise.TopItems.ShouldHaveSingleItem();
            topItem.Title.ShouldBe("Terminator: Dark Fate");
            topItem.IDs.ShouldNotBeNull();
            topItem.IDs.Simkl.ShouldBe(416610U);
            franchise.UpdatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-06-06T02:26:53Z"));
            franchise.CreatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2023-05-03T18:04:03Z"));
        }
    }
}
