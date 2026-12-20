namespace SimklNET.Json.TV
{
    public sealed class SimklShowDetailsTests
    {
        [Fact]
        public void TestSimklShowDetailsDefaultConstructor()
        {
            var show = new SimklShowDetails();

            show.Title.ShouldBeNull();
            show.Year.ShouldBeNull();
            show.Type.ShouldBeNull();
            show.IDs.ShouldBeNull();
            show.ExternalIDs.ShouldBeNull();
            show.Rank.ShouldBeNull();
            show.DropRate.ShouldBeNull();
            show.Poster.ShouldBeNull();
            show.Fanart.ShouldBeNull();
            show.Logo.ShouldBeNull();
            show.Runtime.ShouldBeNull();
            show.Certification.ShouldBeNull();
            show.Country.ShouldBeNull();
            show.OriginalLanguage.ShouldBeNull();
            show.Overview.ShouldBeNull();
            show.Genres.ShouldBeNull();
            show.Network.ShouldBeNull();
            show.Status.ShouldBeNull();
            show.StatusAdditional.ShouldBeNull();
            show.FirstAired.ShouldBeNull();
            show.LastAired.ShouldBeNull();
            show.Airs.ShouldBeNull();
            show.TotalEpisodes.ShouldBeNull();
            show.TotalSpecials.ShouldBeNull();
            show.YearStartEnd.ShouldBeNull();
            show.Ratings.ShouldBeNull();
            show.Trailers.ShouldBeNull();
            show.UsersStats.ShouldBeNull();
            show.UsersRecommendations.ShouldBeNull();
            show.Similar.ShouldBeNull();
            show.Franchises.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklShowDetailsSingleObjectReader()
        {
            SimklShowDetails? show = await TestUtility.DeserializeJsonAsync<SimklShowDetails>("TV\\show.json");

            AssertShow(show);
        }

        [Fact]
        public async Task TestSimklShowDetailsWithFranchisesSingleObjectReader()
        {
            SimklShowDetails? show = await TestUtility.DeserializeJsonAsync<SimklShowDetails>("TV\\show_franchises.json");

            show.ShouldNotBeNull();
            show.Franchises.ShouldNotBeNull();
            SimklFranchise franchise = show.Franchises.ShouldHaveSingleItem();
            franchise.ID.ShouldBe(2827U);
            franchise.Name.ShouldBe("Breaking Bad Franchise (TV Shows)");
            franchise.Slug.ShouldBe("breaking-bad-franchise-tv-shows");
            franchise.Description.ShouldNotBeNull();
            franchise.Description.ShortDescription.ShouldNotBeNull();
            franchise.Description.ShortDescription.ShouldStartWith("A tale of a high school teacher's descent into crime");
            franchise.Counts.ShouldNotBeNull();
            franchise.Counts.Items.ShouldBe(2U);
            franchise.Counts.Likes.ShouldBe(10U);
            franchise.Counts.Followers.ShouldBe(10U);
            franchise.Counts.Comments.ShouldBe(0U);
            franchise.Counts.Collaborators.ShouldBe(0U);
            franchise.UpdatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2023-06-13T14:34:34Z"));
            franchise.CreatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2023-05-03T18:04:59Z"));
            franchise.TopItems.ShouldNotBeNull();
            franchise.TopItems.Count.ShouldBe(2);
            franchise.TopItems[0].Title.ShouldBe("Better Call Saul");
            franchise.TopItems[0].Year.ShouldBe(2015);
            franchise.TopItems[0].ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2015-02-08T00:00:00Z"));
            franchise.TopItems[0].Type.ShouldBe(SimklMediaType.TV);
            franchise.TopItems[0].IDs.ShouldNotBeNull();
            franchise.TopItems[0].IDs!.Simkl.ShouldBe(46614U);
        }

        [Fact]
        public async Task TestSimklShowDetailsWithExternalIDsSingleObjectReader()
        {
            SimklShowDetails? show = await TestUtility.DeserializeJsonAsync<SimklShowDetails>("TV\\show_ext_ids.json");

            show.ShouldNotBeNull();
            show.Title.ShouldBe("Will & Grace");
            show.IDs.ShouldNotBeNull();
            show.IDs.Simkl.ShouldBe(1357U);
            show.IDs.TMDB.ShouldBe("4454");
            show.TotalEpisodes.ShouldBe(246U);
            show.TotalSpecials.ShouldBe(12U);

            show.ExternalIDs.ShouldNotBeNull();
            show.ExternalIDs.MAL.ShouldBeNull();
            show.ExternalIDs.TMDB.ShouldNotBeNull();
            show.ExternalIDs.TMDB.Count.ShouldBe(2);

            SimklExternalTitlePart revival = show.ExternalIDs.TMDB[0];
            revival.ExternalID.ShouldBe("74321");
            revival.Seasons.ShouldBe([new SimklNumberRange(9, 11)]);
            revival.Episodes.ShouldBeNull();
            revival.ExternalSeasons.ShouldBe([new SimklNumberRange(1, 3)]);
            revival.ExternalEpisodes.ShouldBeNull();

            SimklExternalTitlePart special = show.ExternalIDs.TMDB[1];
            special.ExternalID.ShouldBe("74321");
            special.Seasons.ShouldBe([new SimklNumberRange(0)]);
            special.Episodes.ShouldBe([new SimklNumberRange(12)]);
            special.ExternalSeasons.ShouldBe([new SimklNumberRange(0)]);
            special.ExternalEpisodes.ShouldBe([new SimklNumberRange(1)]);
        }

        private static void AssertShow(SimklShowDetails? show)
        {
            show.ShouldNotBeNull();
            show.Title.ShouldBe("Game of Thrones");
            show.Year.ShouldBe(2011);
            show.Type.ShouldBe(SimklItemType.Show);

            show.IDs.ShouldNotBeNull();
            show.IDs.Simkl.ShouldBe(17465U);
            show.IDs.Slug.ShouldBe("game-of-thrones");
            show.IDs.TVDB.ShouldBe("121361");
            show.IDs.TVDBSlug.ShouldBe("game-of-thrones");
            show.IDs.IMDB.ShouldBe("tt0944947");
            show.IDs.TMDB.ShouldBe("1399");
            show.IDs.TraktSlug.ShouldBe("game-of-thrones");
            show.ExternalIDs.ShouldBeNull();

            show.Rank.ShouldBe(6U);
            show.DropRate.ShouldBe("1.2%");
            show.Poster.ShouldBe("57/5742576cd8f59fcb0");
            show.Fanart.ShouldBe("65/651708e80d87bb93");
            show.Logo.ShouldBe("21/21109223c7ff854557");
            show.Runtime.ShouldBe(52U);
            show.Certification.ShouldBe("TV-MA");
            show.Country.ShouldBe("US");
            show.OriginalLanguage.ShouldBe("en");
            show.Overview.ShouldNotBeNull();
            show.Overview.ShouldStartWith("Seven noble families fight for control");
            show.Genres.ShouldBe(["Drama", "Fantasy", "Adventure"]);
            show.Network.ShouldBe("HBO");
            show.Status.ShouldBe("ended");
            show.StatusAdditional.ShouldBeNull();
            show.FirstAired.ShouldBe(TestUtility.ParseUTCDateTime("2011-04-18T01:00:00Z"));
            show.LastAired.ShouldBe(TestUtility.ParseUTCDateTime("2019-05-20T01:00:00Z"));

            show.Airs.ShouldNotBeNull();
            show.Airs.Day.ShouldBe("Sunday");
            show.Airs.Time.ShouldBe("09:00 PM");
            show.Airs.Timezone.ShouldBe("America/New_York");

            show.TotalEpisodes.ShouldBe(73U);
            show.TotalSpecials.ShouldBe(55U);
            show.YearStartEnd.ShouldBe("2011-2019");

            show.Ratings.ShouldNotBeNull();
            show.Ratings.Simkl.ShouldNotBeNull();
            show.Ratings.Simkl.Rating.ShouldBe(9.1f);
            show.Ratings.Simkl.Votes.ShouldBe(1270U);
            show.Ratings.IMDB.ShouldNotBeNull();
            show.Ratings.IMDB.Rating.ShouldBe(9.2f);
            show.Ratings.IMDB.Votes.ShouldBe(2287000U);

            show.Trailers.ShouldNotBeNull();
            show.Trailers.Count.ShouldBe(7);
            show.Trailers[0].Name.ShouldBe("Game of Thrones | Official Series Trailer");
            show.Trailers[0].YouTubeID.ShouldBe("KPLWWIOCOOQ");
            show.Trailers[0].Size.ShouldBe(1080U);
            show.Trailers.Select(trailer => trailer.Type).ShouldBe(
            [
                SimklTrailerType.Trailer, SimklTrailerType.Trailer, SimklTrailerType.Teaser, SimklTrailerType.Featurette,
                SimklTrailerType.BehindTheScenes, SimklTrailerType.BehindTheScenes, SimklTrailerType.OpeningCredits
            ]);

            show.UsersStats.ShouldNotBeNull();
            show.UsersStats.Watching.ShouldBe(39021U);
            show.UsersStats.PlanToWatch.ShouldBe(28050U);
            show.UsersStats.Completed.ShouldBe(64002U);
            show.UsersStats.Hold.ShouldBe(571U);
            show.UsersStats.Dropped.ShouldBe(1368U);
            show.UsersStats.Total.ShouldBe(133012U);

            show.UsersRecommendations.ShouldNotBeNull();
            show.UsersRecommendations.Count.ShouldBe(2);
            SimklRelatedItem recommendation = show.UsersRecommendations[0];
            recommendation.Title.ShouldBe("Breaking Bad");
            recommendation.Year.ShouldBe(2008);
            recommendation.Poster.ShouldBe("97/978264e8bbc2303");
            recommendation.Fanart.ShouldBe("97/97857fa360b6cc6");
            recommendation.Logo.ShouldBe("21/21108183af2f5fb20e");
            recommendation.Type.ShouldBe(SimklMediaType.TV);
            recommendation.UsersPercent.ShouldBeNull();
            recommendation.UsersCount.ShouldBe(0U);
            recommendation.IDs.ShouldNotBeNull();
            recommendation.IDs.Simkl.ShouldBe(11121U);
            recommendation.IDs.IMDB.ShouldBe("tt0903747");

            show.Similar.ShouldNotBeNull();
            show.Similar.Count.ShouldBe(3);
            show.Similar[0].Title.ShouldBe("House of the Dragon");
            show.Similar[0].Type.ShouldBe(SimklMediaType.TV);
            show.Similar[0].UsersCount.ShouldBeNull();
            show.Similar[0].IDs.ShouldNotBeNull();
            show.Similar[0].IDs!.Simkl.ShouldBe(1197910U);
        }
    }
}
