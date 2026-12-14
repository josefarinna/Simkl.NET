namespace SimklNET.Json.Trending
{
    public sealed class SimklTrendingListsTests
    {
        [Fact]
        public void TestSimklTrendingGenreDefaultConstructor()
        {
            var genre = new SimklTrendingGenre();

            genre.Name.ShouldBeNull();
            genre.Slug.ShouldBeNull();
            genre.Count.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklTrendingGenresFromJson()
        {
            IReadOnlyList<SimklTrendingGenre>? genres = await TestUtility.DeserializeJsonListAsync<SimklTrendingGenre>("Trending\\genres.json");

            genres.ShouldNotBeNull();
            genres.Count.ShouldBe(3);

            genres[0].Name.ShouldBe("Action");
            genres[0].Slug.ShouldBe("action");
            genres[0].Count.ShouldBe(500U);
            genres[1].Name.ShouldBe("Adventure");
            genres[1].Slug.ShouldBe("adventure");
            genres[1].Count.ShouldBe(500U);
            genres[2].Name.ShouldBe("Animation");
            genres[2].Slug.ShouldBe("animation");
            genres[2].Count.ShouldBe(500U);
        }

        [Fact]
        public void TestSimklTrendingGenreToJson()
            => TestUtility.SerializeObject(new SimklTrendingGenre { Name = "Science Fiction", Slug = "science-fiction", Count = 120 })
                .ShouldBe("""{"name":"Science Fiction","slug":"science-fiction","count":120}""");

        [Fact]
        public void TestSimklCatalogItemDefaultConstructor()
        {
            var item = new SimklCatalogItem();

            item.Title.ShouldBeNull();
            item.IDs.ShouldBeNull();
            item.ReleaseDate.ShouldBeNull();
            item.Ratings.ShouldBeNull();
            item.AltTitles.ShouldBeNull();
            item.Genres.ShouldBeNull();
            item.Studios.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCatalogItemsFromJson()
        {
            IReadOnlyList<SimklCatalogItem>? movies = await TestUtility.DeserializeJsonListAsync<SimklCatalogItem>("Trending\\movies.json");

            movies.ShouldNotBeNull();
            movies.Count.ShouldBe(2);

            SimklCatalogItem movie = movies[0];

            movie.Title.ShouldBe("Queen at Sea");
            movie.Url.ShouldBe("/movies/1990043/queen-at-sea");
            movie.AltTitles.ShouldNotBeNull();
            movie.AltTitles.Count.ShouldBe(2);
            movie.AltTitles[0].Name.ShouldBe("Королева у моря");
            movie.AltTitles[0].LanguageCode.ShouldBe(22);
            movie.AltTitles[0].Type.ShouldBe("official");
            movie.AltTitles[1].Name.ShouldBe("퀸 앳 씨");
            movie.AltTitles[1].LanguageCode.ShouldBe(32);
            movie.Poster.ShouldBe("21/2145217732675715a3");
            movie.Fanart.ShouldBe("20/2094766914d4ab9d82");
            movie.Logo.ShouldBe("21/21311727f7deabf0c4");
            movie.IDs.ShouldNotBeNull();
            movie.IDs.SimklID.ShouldBe(1990043U);
            movie.IDs.Slug.ShouldBe("queen-at-sea");
            movie.IDs.IMDB.ShouldBe("tt27541205");
            movie.IDs.TMDB.ShouldBe("1021848");
            movie.IDs.TVDB.ShouldBe("377262");
            movie.IDs.TVDBSlug.ShouldBe("queen-at-sea");
            movie.IDs.TraktSlug.ShouldBe("a-queen-at-sea");
            movie.IDs.Letterboxd.ShouldBe("a-queen-at-sea");
            movie.ReleaseDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-09-18T00:00:00Z"));
            movie.Rank.ShouldBe(53232U);
            movie.DropRate.ShouldBe("17.4%");
            movie.Watched.ShouldBe(19U);
            movie.PlanToWatch.ShouldBe(54U);
            movie.Watching.ShouldBe(1U);
            movie.Completed.ShouldBe(18U);
            movie.Ratings!.Simkl!.Rating.ShouldBe(8.2f);
            movie.Ratings.Simkl.Votes.ShouldBe(5U);
            movie.Ratings.IMDB!.Rating.ShouldBe(7.5f);
            movie.Ratings.IMDB.Votes.ShouldBe(1633U);
            movie.Country.ShouldBe("us");
            movie.OriginalLanguage.ShouldBe("en");
            movie.Runtime.ShouldBe("2h 1m");
            movie.Status.ShouldBe("ended");
            movie.DVDDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-11T00:00:00Z"));
            movie.Certification.ShouldBe("NR");
            movie.Director.ShouldBe("Lance Hammer");
            movie.Metadata.ShouldBe("September 18, 2026 • Box office $410,361");
            movie.Overview.ShouldNotBeNull();
            movie.Overview.ShouldStartWith("As advanced dementia erodes");
            movie.Genres.ShouldBe(["Drama", "Thriller"]);
            movie.Trailer.ShouldBe("AyYaNvtC2i0");
            movie.Theater.ShouldBe(TestUtility.ParseUTCDateTime("2026-10-30T00:00:00Z"));

            movies[1].Title.ShouldBe("Bad Day");
            movies[1].IDs!.SimklID.ShouldBe(2862053U);
            movies[1].Watched.ShouldBe(688U);
        }
    }
}
