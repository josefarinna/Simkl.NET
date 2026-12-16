namespace SimklNET.Json.Ratings
{
    public sealed class SimklWatchlistRatingsTests
    {
        [Fact]
        public void TestSimklWatchlistRatingsDefaultConstructor()
        {
            var ratings = new SimklWatchlistRatings();

            ratings.ID.ShouldBe(0U);
            ratings.Type.ShouldBeNull();
            ratings.Link.ShouldBeNull();
            ratings.ReleaseStatus.ShouldBeNull();
            ratings.ReleaseYear.ShouldBeNull();
            ratings.Rank.ShouldBeNull();
            ratings.Simkl.ShouldBeNull();
            ratings.IMDB.ShouldBeNull();
            ratings.MAL.ShouldBeNull();

            var rating = new SimklWatchlistRating();

            rating.Rating.ShouldBeNull();
            rating.Votes.ShouldBeNull();
            rating.Rank.ShouldBeNull();
            rating.DropRate.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklWatchlistRatingsArrayReader()
        {
            IReadOnlyList<SimklWatchlistRatings>? items = await TestUtility.DeserializeJsonListAsync<SimklWatchlistRatings>("Ratings\\ratings_all.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(4);

            SimklWatchlistRatings show = items[0];
            show.ID.ShouldBe(1729U);
            show.Type.ShouldBe(SimklMediaType.TV);
            show.Link.ShouldBe("https://simkl.com/tv/1729/two-and-a-half-men");
            show.ReleaseStatus.ShouldBe("ended");
            show.ReleaseYear.ShouldBe(2003);
            show.Rank.ShouldBe(6609U);
            show.Simkl.ShouldNotBeNull();
            show.Simkl.Rating.ShouldBe(7.3f);
            show.Simkl.Votes.ShouldBe(1952U);
            show.Simkl.Rank.ShouldBeNull();
            show.Simkl.DropRate.ShouldBe("6.7%");
            show.IMDB.ShouldNotBeNull();
            show.IMDB.Rating.ShouldBe(7.1f);
            show.IMDB.Votes.ShouldBe(302764U);
            show.IMDB.DropRate.ShouldBeNull();
            show.MAL.ShouldBeNull();

            SimklWatchlistRatings movie = items[1];
            movie.ID.ShouldBe(53078U);
            movie.Type.ShouldBe(SimklMediaType.Movie);
            movie.Link.ShouldBe("https://simkl.com/movies/53078/star-wars");
            movie.ReleaseStatus.ShouldBe("released");
            movie.ReleaseYear.ShouldBe(1977);
            movie.Rank.ShouldBe(51U);
            movie.Simkl!.DropRate.ShouldBe("0.2%");
            movie.IMDB!.Rating.ShouldBe(8.6f);

            SimklWatchlistRatings anime = items[2];
            anime.ID.ShouldBe(36227U);
            anime.Type.ShouldBe(SimklMediaType.Anime);
            anime.ReleaseYear.ShouldBe(2008);
            anime.Rank.ShouldBe(652U);
            anime.MAL.ShouldNotBeNull();
            anime.MAL.Rating.ShouldBe(8f);
            anime.MAL.Votes.ShouldBe(1493519U);
            anime.MAL.Rank.ShouldBe(737U);
            anime.IMDB.ShouldNotBeNull();
            anime.IMDB.Votes.ShouldBe(771U);

            SimklWatchlistRatings upcoming = items[3];
            upcoming.ID.ShouldBe(3265400U);
            upcoming.ReleaseStatus.ShouldBe("ongoing");
            upcoming.ReleaseYear.ShouldBeNull();
            upcoming.Rank.ShouldBeNull();
            upcoming.Simkl!.Votes.ShouldBe(6U);
            upcoming.IMDB.ShouldBeNull();
            upcoming.MAL.ShouldNotBeNull();
            upcoming.MAL.Rating.ShouldBeNull();
            upcoming.MAL.Votes.ShouldBeNull();
            upcoming.MAL.Rank.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklWatchlistRatingsWithDefaultFieldsArrayReader()
        {
            IReadOnlyList<SimklWatchlistRatings>? items = await TestUtility.DeserializeJsonListAsync<SimklWatchlistRatings>("Ratings\\ratings_tv.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].ID.ShouldBe(1729U);
            items[0].Type.ShouldBeNull();
            items[0].Link.ShouldBeNull();
            items[0].Rank.ShouldBeNull();
            items[0].Simkl.ShouldNotBeNull();
            items[0].Simkl!.Rating.ShouldBe(7.3f);
            items[0].IMDB.ShouldBeNull();
            items[1].ID.ShouldBe(2090U);
            items[1].Simkl!.DropRate.ShouldBe("7.5%");
        }

        [Fact]
        public void TestSimklWatchlistRatingsToJson()
        {
            var ratings = new SimklWatchlistRatings
            {
                ID = 36227,
                Type = SimklMediaType.Anime,
                Rank = 652,
                Simkl = new SimklWatchlistRating { Rating = 8.5f, Votes = 6012, DropRate = "1.7%" },
                MAL = new SimklWatchlistRating { Rating = 8f, Votes = 1493519, Rank = 737 }
            };

            TestUtility.SerializeObject(ratings).ShouldBe(
                """{"id":36227,"type":"anime","rank":652,"simkl":{"rating":8.5,"votes":6012,"droprate":"1.7%"},"mal":{"rating":8,"votes":1493519,"rank":737}}""");
        }
    }
}
