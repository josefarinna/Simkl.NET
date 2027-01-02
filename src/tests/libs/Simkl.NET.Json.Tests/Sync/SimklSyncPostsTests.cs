namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncPostsTests
    {
        private static readonly DateTime WatchedAt = TestUtility.ParseUTCDateTime("2026-05-15T22:30:00Z");

        [Fact]
        public async Task TestSimklSyncAddToListPostFromJson()
        {
            SimklSyncAddToListPost? post = await TestUtility.DeserializeJsonAsync<SimklSyncAddToListPost>("Sync/addtolistpost_request.json");

            post.ShouldNotBeNull();
            post.To.ShouldBe(SimklWatchlistStatus.PlanToWatch);

            post.Movies.ShouldNotBeNull();
            post.Movies.Count.ShouldBe(1);
            post.Movies[0].Title.ShouldBeNull();
            post.Movies[0].To.ShouldBeNull();
            post.Movies[0].IDs!.Simkl.ShouldBe(752138U);

            post.Shows.ShouldNotBeNull();
            post.Shows.Count.ShouldBe(1);
            post.Shows[0].Title.ShouldBe("The Walking Dead");
            post.Shows[0].Year.ShouldBe(2010);
            post.Shows[0].To.ShouldBe(SimklWatchlistStatus.Watching);
            post.Shows[0].IDs!.TVDB.ShouldBe("153021");

            post.Anime.ShouldNotBeNull();
            post.Anime.Count.ShouldBe(1);
            post.Anime[0].To.ShouldBe(SimklWatchlistStatus.Completed);
            post.Anime[0].IDs!.MAL.ShouldBe("1");
        }

        [Fact]
        public async Task TestSimklSyncAddToListPostSerialization()
        {
            var post = new SimklSyncAddToListPost
            {
                To = SimklWatchlistStatus.PlanToWatch,
                Movies = [new SimklSyncListItem { IDs = new SimklIDs { Simkl = 752138 } }],
                Shows = [new SimklSyncListItem { Title = "The Walking Dead", Year = 2010, To = SimklWatchlistStatus.Watching, IDs = new SimklIDs { TVDB = "153021" } }],
                Anime = [new SimklSyncListItem { To = SimklWatchlistStatus.Completed, IDs = new SimklIDs { MAL = "1" } }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/addtolistpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklSyncAddToListPostSerializationOmitsNullValues()
        {
            var post = new SimklSyncAddToListPost
            {
                Movies = [new SimklSyncListItem { IDs = new SimklIDs { Simkl = 752138 } }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/addtolistpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklSyncAddToListPostValidate()
        {
            var post = new SimklSyncAddToListPost();
            Action act = () => post.Validate();
            act.ShouldThrow<SimklPostValidationException>();

            post.Movies = [new SimklSyncListItem { IDs = new SimklIDs { Simkl = 752138 } }];
            post.Validate();

            post.To = SimklWatchlistStatus.Unspecified;
            act.ShouldThrow<SimklPostValidationException>();

            Should.NotThrow(new SimklSyncAddToListPost { Shows = [new SimklSyncListItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
            Should.NotThrow(new SimklSyncAddToListPost { Anime = [new SimklSyncListItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
        }

        [Fact]
        public async Task TestSimklSyncHistoryPostFromJson()
        {
            SimklSyncHistoryPost? post = await TestUtility.DeserializeJsonAsync<SimklSyncHistoryPost>("Sync/historypost_request.json");

            post.ShouldNotBeNull();
            post.Episodes.ShouldBeNull();

            post.Movies.ShouldNotBeNull();
            post.Movies.Count.ShouldBe(1);
            post.Movies[0].Title.ShouldBe("Dune: Part Two");
            post.Movies[0].Year.ShouldBe(2024);
            post.Movies[0].IDs!.Simkl.ShouldBe(1015859U);
            post.Movies[0].WatchedAt.ShouldBe(WatchedAt);

            post.Shows.ShouldNotBeNull();
            post.Shows.Count.ShouldBe(1);
            post.Shows[0].IDs!.IMDB.ShouldBe("tt0903747");
            post.Shows[0].Status.ShouldBe(SimklWatchlistStatus.Completed);
            post.Shows[0].Rating.ShouldBe(10);
            post.Shows[0].Memo.ShouldNotBeNull();
            post.Shows[0].Memo!.Text.ShouldBe("Only for me");
            post.Shows[0].Memo!.IsPrivate.ShouldBe(true);
            post.Shows[0].Seasons.ShouldNotBeNull();
            post.Shows[0].Seasons!.Count.ShouldBe(1);
            post.Shows[0].Seasons![0].Number.ShouldBe(1U);
            post.Shows[0].Seasons![0].Episodes.ShouldNotBeNull();
            post.Shows[0].Seasons![0].Episodes!.Count.ShouldBe(1);
            post.Shows[0].Seasons![0].Episodes![0].Number.ShouldBe(1U);
            post.Shows[0].UseTMDBSeasons.ShouldBe(true);

            post.Anime.ShouldNotBeNull();
            post.Anime.Count.ShouldBe(1);
            post.Anime[0].IDs!.Simkl.ShouldBe(37089U);
            post.Anime[0].IsRewatch.ShouldBe(true);
            post.Anime[0].RewatchID.ShouldBe(7484U);
            post.Anime[0].UseTVDBAnimeSeasons.ShouldBe(true);
        }

        [Fact]
        public async Task TestSimklSyncHistoryPostSerialization()
        {
            var post = new SimklSyncHistoryPost
            {
                Movies =
                [
                    new SimklSyncHistoryItem
                    {
                        Title = "Dune: Part Two",
                        Year = 2024,
                        IDs = new SimklIDs { Simkl = 1015859 },
                        WatchedAt = WatchedAt
                    }
                ],
                Shows =
                [
                    new SimklSyncHistoryItem
                    {
                        IDs = new SimklIDs { IMDB = "tt0903747" },
                        Status = SimklWatchlistStatus.Completed,
                        Rating = 10,
                        Memo = new SimklMemo { Text = "Only for me", IsPrivate = true },
                        Seasons = [new SimklSyncSeason { Number = 1, Episodes = [new SimklSyncEpisode { Number = 1 }] }],
                        UseTMDBSeasons = true
                    }
                ],
                Anime =
                [
                    new SimklSyncHistoryItem
                    {
                        IDs = new SimklIDs { Simkl = 37089 },
                        IsRewatch = true,
                        RewatchID = 7484,
                        UseTVDBAnimeSeasons = true
                    }
                ]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/historypost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklSyncHistoryPostSerializationOmitsNullValues()
        {
            var post = new SimklSyncHistoryPost
            {
                Movies = [new SimklSyncHistoryItem { IDs = new SimklIDs { Simkl = 1015859 } }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/historypost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklSyncHistoryPostValidate()
        {
            var post = new SimklSyncHistoryPost();
            Action act = () => post.Validate();
            act.ShouldThrow<SimklPostValidationException>();

            post.Episodes = [new SimklSyncHistoryEpisode { IDs = new SimklIDs { Simkl = 1 } }];
            post.Validate();

            Should.NotThrow(new SimklSyncHistoryPost { Movies = [new SimklSyncHistoryItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
            Should.NotThrow(new SimklSyncHistoryPost { Shows = [new SimklSyncHistoryItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
            Should.NotThrow(new SimklSyncHistoryPost { Anime = [new SimklSyncHistoryItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
        }

        [Fact]
        public async Task TestSimklSyncMemosPostFromJson()
        {
            SimklSyncMemosPost? post = await TestUtility.DeserializeJsonAsync<SimklSyncMemosPost>("Sync/memospost_request.json");

            post.ShouldNotBeNull();
            post.Movies.ShouldBeNull();
            post.Anime.ShouldBeNull();
            post.Shows.ShouldNotBeNull();
            post.Shows.Count.ShouldBe(1);
            post.Shows[0].Title.ShouldBe("Fleabag");
            post.Shows[0].Year.ShouldBe(2016);
            post.Shows[0].IDs!.IMDB.ShouldBe("tt5687612");
            post.Shows[0].Memo.ShouldNotBeNull();
            post.Shows[0].Memo!.Text.ShouldBe("Rewatch with subtitles");
            post.Shows[0].Memo!.IsPrivate.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncMemosPostSerialization()
        {
            var post = new SimklSyncMemosPost
            {
                Shows = [new SimklSyncMemoItem { Title = "Fleabag", Year = 2016, IDs = new SimklIDs { IMDB = "tt5687612" }, Memo = new SimklMemo { Text = "Rewatch with subtitles" } }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/memospost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklSyncMemosPostSerializationOmitsNullValues()
        {
            var post = new SimklSyncMemosPost
            {
                Shows = [new SimklSyncMemoItem { IDs = new SimklIDs { IMDB = "tt5687612" }, Memo = new SimklMemo { Text = "Rewatch with subtitles" } }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/memospost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklSyncMemosPostValidate()
        {
            var post = new SimklSyncMemosPost();
            Action act = () => post.Validate();
            act.ShouldThrow<SimklPostValidationException>();

            post.Anime = [new SimklSyncMemoItem { IDs = new SimklIDs { Simkl = 37089 } }];
            post.Validate();

            Should.NotThrow(new SimklSyncMemosPost { Movies = [new SimklSyncMemoItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
            Should.NotThrow(new SimklSyncMemosPost { Shows = [new SimklSyncMemoItem { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
        }

        [Fact]
        public async Task TestSimklSyncRatingsPostFromJson()
        {
            SimklSyncRatingsPost? post = await TestUtility.DeserializeJsonAsync<SimklSyncRatingsPost>("Sync/ratingspost_request.json");

            post.ShouldNotBeNull();
            post.Anime.ShouldBeNull();

            post.Movies.ShouldNotBeNull();
            post.Movies.Count.ShouldBe(1);
            post.Movies[0].IDs!.Simkl.ShouldBe(752138U);
            post.Movies[0].Rating.ShouldBe(7);
            post.Movies[0].RatedAt.ShouldBe(WatchedAt);

            post.Shows.ShouldNotBeNull();
            post.Shows.Count.ShouldBe(1);
            post.Shows[0].IDs!.Simkl.ShouldBe(2090U);
            post.Shows[0].Rating.ShouldBe(9);
            post.Shows[0].RatedAt.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncRatingsPostSerialization()
        {
            var post = new SimklSyncRatingsPost
            {
                Movies = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 752138 }, Rating = 7, RatedAt = WatchedAt }],
                Shows = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 2090 }, Rating = 9 }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/ratingspost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklSyncRatingsPostSerializationOmitsNullValues()
        {
            var post = new SimklSyncRatingsPost
            {
                Movies = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 752138 }, Rating = 7 }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/ratingspost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklSyncRatingsPostValidate()
        {
            var post = new SimklSyncRatingsPost();
            Action act = () => post.Validate();
            act.ShouldThrow<SimklPostValidationException>();

            post.Shows = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 2090 }, Rating = 9 }];
            post.Validate();

            Should.NotThrow(new SimklSyncRatingsPost { Movies = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 1 }, Rating = 9 }] }.Validate);
            Should.NotThrow(new SimklSyncRatingsPost { Anime = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 1 }, Rating = 9 }] }.Validate);
        }

        [Fact]
        public async Task TestSimklSyncWatchedLookupItemsFromJson()
        {
            IReadOnlyList<SimklSyncWatchedLookupItem>? items = await TestUtility.DeserializeJsonListAsync<SimklSyncWatchedLookupItem>("Sync/watchedlookupitems_request.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].Title.ShouldBeNull();
            items[0].IDs!.Simkl.ShouldBe(2090U);
            items[0].Type.ShouldBe(SimklItemType.Show);
            items[0].Season.ShouldBe(1U);
            items[0].Episode.ShouldBe(3U);
            items[1].Title.ShouldBe("Inception");
            items[1].Year.ShouldBe(2010);
            items[1].IDs.ShouldBeNull();
            items[1].Type.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncWatchedLookupItemsSerialization()
        {
            var items = new List<SimklSyncWatchedLookupItem>
            {
                new() { IDs = new SimklIDs { Simkl = 2090 }, Type = SimklItemType.Show, Season = 1, Episode = 3 },
                new() { Title = "Inception", Year = 2010 }
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/watchedlookupitems_request.json");
            TestUtility.SerializeObject<IList<SimklSyncWatchedLookupItem>>(items).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklSyncWatchedLookupItemsSerializationOmitsNullValues()
        {
            var items = new List<SimklSyncWatchedLookupItem>
            {
                new() { IDs = new SimklIDs { Simkl = 2090 } }
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Sync/watchedlookupitems_request_minimal.json");
            TestUtility.SerializeObject<IList<SimklSyncWatchedLookupItem>>(items).ShouldBe(expectedJson);
        }
    }
}
