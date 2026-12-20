namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncAllItemsTests
    {
        [Fact]
        public void TestSimklSyncAllItemsDefaultConstructor()
        {
            var allItems = new SimklSyncAllItems();

            allItems.Shows.ShouldBeNull();
            allItems.Movies.ShouldBeNull();
            allItems.Anime.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncAllItemsFromJson()
        {
            SimklSyncAllItems? allItems = await TestUtility.DeserializeJsonAsync<SimklSyncAllItems>("Sync\\allitems.json");

            allItems.ShouldNotBeNull();

            // Show
            allItems.Shows.ShouldNotBeNull();
            allItems.Shows.Count.ShouldBe(1);

            SimklSyncLibraryItem show = allItems.Shows[0];

            show.AddedToWatchlistAt.ShouldBe(TestUtility.ParseUTCDateTime("2014-11-12T18:42:53Z"));
            show.LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-04T19:40:59Z"));
            show.UserRatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-05T10:00:00Z"));
            show.UserRating.ShouldBe(9);
            show.Status.ShouldBe(SimklWatchlistStatus.Watching);
            show.LastWatched.ShouldBe("S08E02");
            show.NextToWatch.ShouldBe("S08E03");
            show.WatchedEpisodesCount.ShouldBe(126U);
            show.TotalEpisodesCount.ShouldBe(165U);
            show.NotAiredEpisodesCount.ShouldBe(11U);
            show.Movie.ShouldBeNull();
            show.AnimeType.ShouldBeNull();
            show.MappedTVDBSeasons.ShouldBeNull();
            show.IsRewatch.ShouldBe(false);
            show.RewatchID.ShouldBeNull();
            show.RewatchStatus.ShouldBeNull();

            show.Show.ShouldNotBeNull();
            show.Show.Title.ShouldBe("Futurama");
            show.Show.Poster.ShouldBe("18/18421459bbf0f06beb");
            show.Show.Year.ShouldBe(1999);
            show.Show.Runtime.ShouldBe(22U);
            show.Show.IDs.ShouldNotBeNull();
            show.Show.IDs.Simkl.ShouldBe(3407U);
            show.Show.IDs.Slug.ShouldBe("futurama");
            show.Show.IDs.IMDB.ShouldBe("tt0149460");
            show.Show.IDs.TVDB.ShouldBe("73871");
            show.Show.IDs.TMDB.ShouldBeNull();
            show.Show.ExternalIDs.ShouldBeNull();

            show.Memo.ShouldNotBeNull();
            show.Memo.Text.ShouldBe("Rewatch with subtitles");
            show.Memo.IsPrivate.ShouldBe(true);

            show.NextToWatchInfo.ShouldNotBeNull();
            show.NextToWatchInfo.Title.ShouldBe("How the West Was 1010001");
            show.NextToWatchInfo.Season.ShouldBe(8U);
            show.NextToWatchInfo.Episode.ShouldBe(3U);
            show.NextToWatchInfo.Date.ShouldBe(new DateTimeOffset(2023, 8, 7, 7, 0, 0, TimeSpan.FromHours(2)));

            show.Seasons.ShouldNotBeNull();
            show.Seasons.Count.ShouldBe(1);
            show.Seasons[0].Number.ShouldBe(8U);
            show.Seasons[0].Episodes.ShouldNotBeNull();
            show.Seasons[0].Episodes!.Count.ShouldBe(2);
            show.Seasons[0].Episodes![0].Number.ShouldBe(1U);
            show.Seasons[0].Episodes![0].WatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-04T19:00:00Z"));
            show.Seasons[0].Episodes![0].TVDB.ShouldBeNull();
            show.Seasons[0].Episodes![0].TMDB.ShouldNotBeNull();
            show.Seasons[0].Episodes![0].TMDB!.Season.ShouldBe(8U);
            show.Seasons[0].Episodes![0].TMDB!.Episode.ShouldBe(1U);
            show.Seasons[0].Episodes![0].IDs.ShouldNotBeNull();
            show.Seasons[0].Episodes![0].IDs!.TVDBID.ShouldBe(9781234U);
            show.Seasons[0].Episodes![0].Runtime.ShouldBe(23U);
            show.Seasons[0].Episodes![1].Number.ShouldBe(2U);
            show.Seasons[0].Episodes![1].WatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-04T19:40:59Z"));
            show.Seasons[0].Episodes![1].TMDB.ShouldBeNull();
            show.Seasons[0].Episodes![1].IDs!.TVDBID.ShouldBe(9781235U);
            show.Seasons[0].Episodes![1].Runtime.ShouldBe(22U);

            // Anime
            allItems.Anime.ShouldNotBeNull();
            allItems.Anime.Count.ShouldBe(1);

            SimklSyncLibraryItem anime = allItems.Anime[0];

            anime.AddedToWatchlistAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-16T14:02:10Z"));
            anime.LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-16T14:02:11Z"));
            anime.UserRatedAt.ShouldBeNull();
            anime.UserRating.ShouldBeNull();
            anime.Status.ShouldBe(SimklWatchlistStatus.Completed);
            anime.LastWatched.ShouldBe("E2");
            anime.NextToWatch.ShouldBeNull();
            anime.WatchedEpisodesCount.ShouldBe(2U);
            anime.TotalEpisodesCount.ShouldBe(26U);
            anime.NotAiredEpisodesCount.ShouldBe(0U);
            anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            anime.MappedTVDBSeasons.ShouldBe([1, 2]);
            anime.IsRewatch.ShouldBe(true);
            anime.RewatchID.ShouldBe(7484U);
            anime.RewatchStatus.ShouldBe(SimklRewatchStatus.Active);
            anime.NextToWatchInfo.ShouldBeNull();

            anime.Memo.ShouldNotBeNull();
            anime.Memo.Text.ShouldBeNull();
            anime.Memo.IsPrivate.ShouldBeNull();

            anime.Show.ShouldNotBeNull();
            anime.Show.Title.ShouldBe("Cowboy Bebop");
            anime.Show.Poster.ShouldBe("36/36842f1bceb6b39");
            anime.Show.Year.ShouldBe(1998);
            anime.Show.Runtime.ShouldBe(25U);
            anime.Show.IDs.ShouldNotBeNull();
            anime.Show.IDs.Simkl.ShouldBe(37089U);
            anime.Show.IDs.Slug.ShouldBe("cowboy-bebop");
            anime.Show.IDs.MAL.ShouldBe("1");
            anime.Show.IDs.AniDB.ShouldBe("23");
            anime.Show.IDs.AniList.ShouldBe("1");
            anime.Show.IDs.Kitsu.ShouldBe("1");

            anime.Show.ExternalIDs.ShouldNotBeNull();
            anime.Show.ExternalIDs.TMDB.ShouldBeNull();
            anime.Show.ExternalIDs.MAL.ShouldNotBeNull();
            anime.Show.ExternalIDs.MAL.Count.ShouldBe(2);
            anime.Show.ExternalIDs.MAL[0].ExternalID.ShouldBe("4037");
            anime.Show.ExternalIDs.MAL[0].Seasons.ShouldBe([new SimklNumberRange(0)]);
            anime.Show.ExternalIDs.MAL[0].Episodes.ShouldBe([new SimklNumberRange(1)]);
            anime.Show.ExternalIDs.MAL[0].ExternalSeasons.ShouldBeNull();
            anime.Show.ExternalIDs.MAL[0].ExternalEpisodes.ShouldBe([new SimklNumberRange(1)]);
            anime.Show.ExternalIDs.MAL[1].ExternalID.ShouldBe("17205");
            anime.Show.ExternalIDs.MAL[1].Seasons.ShouldBe([new SimklNumberRange(0)]);
            anime.Show.ExternalIDs.MAL[1].Episodes.ShouldBe([new SimklNumberRange(3)]);
            anime.Show.ExternalIDs.MAL[1].ExternalSeasons.ShouldBeNull();
            anime.Show.ExternalIDs.MAL[1].ExternalEpisodes.ShouldBe([new SimklNumberRange(1)]);

            anime.Seasons.ShouldNotBeNull();
            anime.Seasons.Count.ShouldBe(1);
            anime.Seasons[0].Number.ShouldBe(1U);
            anime.Seasons[0].Episodes.ShouldNotBeNull();
            anime.Seasons[0].Episodes!.Count.ShouldBe(1);
            anime.Seasons[0].Episodes![0].Number.ShouldBe(1U);
            anime.Seasons[0].Episodes![0].WatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-16T14:02:10Z"));
            anime.Seasons[0].Episodes![0].TVDB.ShouldNotBeNull();
            anime.Seasons[0].Episodes![0].TVDB!.Season.ShouldBe(1U);
            anime.Seasons[0].Episodes![0].TVDB!.Episode.ShouldBe(1U);
            anime.Seasons[0].Episodes![0].TMDB.ShouldNotBeNull();
            anime.Seasons[0].Episodes![0].TMDB!.Season.ShouldBe(1U);
            anime.Seasons[0].Episodes![0].TMDB!.Episode.ShouldBe(1U);
            anime.Seasons[0].Episodes![0].IDs!.TVDBID.ShouldBe(219121U);
            anime.Seasons[0].Episodes![0].Runtime.ShouldBe(30U);

            // Movie
            allItems.Movies.ShouldNotBeNull();
            allItems.Movies.Count.ShouldBe(1);

            SimklSyncLibraryItem movie = allItems.Movies[0];

            movie.AddedToWatchlistAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-11T11:44:27Z"));
            movie.LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-11T11:30:00Z"));
            movie.UserRatedAt.ShouldBeNull();
            movie.UserRating.ShouldBeNull();
            movie.Status.ShouldBe(SimklWatchlistStatus.Completed);
            movie.LastWatched.ShouldBeNull();
            movie.NextToWatch.ShouldBeNull();
            movie.WatchedEpisodesCount.ShouldBe(0U);
            movie.TotalEpisodesCount.ShouldBe(0U);
            movie.NotAiredEpisodesCount.ShouldBe(0U);
            movie.Show.ShouldBeNull();
            movie.Seasons.ShouldBeNull();
            movie.IsRewatch.ShouldBe(true);
            movie.RewatchID.ShouldBe(2368U);
            movie.RewatchStatus.ShouldBe(SimklRewatchStatus.Completed);

            movie.Movie.ShouldNotBeNull();
            movie.Movie.Title.ShouldBe("The Godfather");
            movie.Movie.Poster.ShouldBe("10/102447562f6b49ff3a");
            movie.Movie.Year.ShouldBe(1972);
            movie.Movie.Runtime.ShouldBe(175U);
            movie.Movie.IDs.ShouldNotBeNull();
            movie.Movie.IDs.Simkl.ShouldBe(53434U);
            movie.Movie.IDs.Slug.ShouldBe("the-godfather");
            movie.Movie.IDs.IMDB.ShouldBe("tt0068646");
            movie.Movie.IDs.TMDB.ShouldBe("238");
            movie.Movie.IDs.TVDB.ShouldBe("275");
        }

        [Fact]
        public async Task TestSimklSyncAllItemsRatingsFromJson()
        {
            SimklSyncAllItems? ratings = await TestUtility.DeserializeJsonAsync<SimklSyncAllItems>("Sync\\ratings.json");

            ratings.ShouldNotBeNull();

            ratings.Shows.ShouldNotBeNull();
            ratings.Shows.Count.ShouldBe(1);
            ratings.Shows[0].LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2016-09-12T13:00:30Z"));
            ratings.Shows[0].UserRatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2021-06-23T13:19:05Z"));
            ratings.Shows[0].UserRating.ShouldBe(5);
            ratings.Shows[0].Status.ShouldBe(SimklWatchlistStatus.Dropped);
            ratings.Shows[0].LastWatched.ShouldBeNull();
            ratings.Shows[0].NextToWatch.ShouldBe("S01E01");
            ratings.Shows[0].Show.ShouldNotBeNull();
            ratings.Shows[0].Show!.Title.ShouldBe("The Last Ship");
            ratings.Shows[0].Show!.Year.ShouldBe(2014);
            ratings.Shows[0].Show!.IDs!.Simkl.ShouldBe(42040U);
            ratings.Shows[0].Show!.IDs!.IMDB.ShouldBe("tt2402207");
            ratings.Shows[0].Show!.IDs!.TVDB.ShouldBe("269533");

            ratings.Anime.ShouldNotBeNull();
            ratings.Anime.Count.ShouldBe(1);
            ratings.Anime[0].UserRatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2021-06-23T13:19:06Z"));
            ratings.Anime[0].UserRating.ShouldBe(10);
            ratings.Anime[0].Status.ShouldBe(SimklWatchlistStatus.Completed);
            ratings.Anime[0].LastWatched.ShouldBe("E148");
            ratings.Anime[0].Show!.Title.ShouldBe("Hunter x Hunter");
            ratings.Anime[0].Show!.IDs!.Simkl.ShouldBe(40398U);
            ratings.Anime[0].Show!.IDs!.MAL.ShouldBe("11061");
            ratings.Anime[0].Show!.IDs!.AniDB.ShouldBe("8550");

            ratings.Movies.ShouldNotBeNull();
            ratings.Movies.Count.ShouldBe(1);
            ratings.Movies[0].LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2014-08-16T18:45:20Z"));
            ratings.Movies[0].UserRatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2021-06-23T13:19:07Z"));
            ratings.Movies[0].UserRating.ShouldBe(6);
            ratings.Movies[0].Status.ShouldBe(SimklWatchlistStatus.Completed);
            ratings.Movies[0].Movie!.Title.ShouldBe("Maleficent");
            ratings.Movies[0].Movie!.Year.ShouldBe(2014);
            ratings.Movies[0].Movie!.IDs!.Simkl.ShouldBe(195258U);
            ratings.Movies[0].Movie!.IDs!.IMDB.ShouldBe("tt1587310");
            ratings.Movies[0].Movie!.IDs!.TMDB.ShouldBe("102651");
        }
    }
}
