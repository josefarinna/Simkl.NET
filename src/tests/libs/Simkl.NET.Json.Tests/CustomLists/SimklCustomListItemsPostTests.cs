namespace SimklNET.Json.CustomLists
{
    public sealed class SimklCustomListItemsPostTests
    {
        [Fact]
        public void TestSimklCustomListItemsPostDefaultConstructor()
        {
            var post = new SimklCustomListItemsPost();

            post.Movies.ShouldBeNull();
            post.Shows.ShouldBeNull();
            post.Anime.ShouldBeNull();

            var item = new SimklCustomListItemPost();

            item.IDs.ShouldBeNull();
            item.Title.ShouldBeNull();
            item.Year.ShouldBeNull();
            item.UserPosition.ShouldBeNull();
            item.Season.ShouldBeNull();
            item.Seasons.ShouldBeNull();
            item.Note.ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListItemsPostToJson()
        {
            var post = new SimklCustomListItemsPost
            {
                Movies =
                [
                    new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = 472214 }, UserPosition = 1, Note = new SimklCustomListItemNote { Public = "Great", Private = "" } },
                    new SimklCustomListItemPost { Title = "The Matrix", Year = 1999 }
                ],
                Anime = [new SimklCustomListItemPost { IDs = new SimklIDs { MAL = "20" }, Season = 1, Seasons = [new SimklCustomListSeasonPost { Number = 2 }] }]
            };

            TestUtility.SerializeObject(post).ShouldBe("""{"movies":[{"ids":{"simkl":472214},"user_position":1,"note":{"public":"Great","private":""}},{"title":"The Matrix","year":1999}],"anime":[{"ids":{"mal":"20"},"season":1,"seasons":[{"number":2}]}]}""");
        }

        [Fact]
        public void TestSimklCustomListItemsPostValidate()
        {
            Should.NotThrow(new SimklCustomListItemsPost { Movies = [new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = 1 } }] }.Validate);
            Should.NotThrow(new SimklCustomListItemsPost { Shows = [new SimklCustomListItemPost { Title = "Dexter" }] }.Validate);
            Should.NotThrow(new SimklCustomListItemsPost { Anime = [new SimklCustomListItemPost { IDs = new SimklIDs { AniList = "20" } }] }.Validate);
            Should.NotThrow(new SimklCustomListItemsPost { Movies = [.. Enumerable.Range(1, 1000).Select(index => new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = (uint)index } })] }.Validate);
        }

        [Fact]
        public void TestSimklCustomListItemsPostValidateThrowsPostValidationException()
        {
            SimklCustomListItemsPost[] invalidPosts =
            [
                new SimklCustomListItemsPost(),
                new SimklCustomListItemsPost { Movies = [] },
                new SimklCustomListItemsPost { Movies = [null!] },
                new SimklCustomListItemsPost { Movies = [new SimklCustomListItemPost()] },
                new SimklCustomListItemsPost { Movies = [new SimklCustomListItemPost { IDs = new SimklIDs(), Title = " " }] },
                new SimklCustomListItemsPost { Anime = [new SimklCustomListItemPost { Title = "Naruto", Seasons = [.. Enumerable.Range(0, 101).Select(index => new SimklCustomListSeasonPost { Number = (uint)index })] }] },
                new SimklCustomListItemsPost { Movies = [.. Enumerable.Range(1, 1001).Select(index => new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = (uint)index } })] }
            ];

            foreach (SimklCustomListItemsPost post in invalidPosts)
                Should.Throw<SimklPostValidationException>(post.Validate);
        }
    }
}
