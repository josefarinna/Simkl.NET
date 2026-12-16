#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.CustomLists
{
    public sealed class CustomListPostRequestsTests
    {
        private static SimklCustomListPost ListPost => new() { Name = "Test", MediaType = SimklCustomListMediaType.Movies };

        private static SimklCustomListItemsPost ItemsPost => new() { Movies = [new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = 472214 } }] };

        [Fact]
        public void TestCustomListCreatePostRequest()
        {
            var request = new CustomListCreatePostRequest { SimklCustomListPost = ListPost };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("lists", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestCustomListUpdatePostRequest()
        {
            var request = new CustomListUpdatePostRequest { ListID = 259709, SimklCustomListPost = new SimklCustomListPost { Name = "Renamed" } };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("lists/259709", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.CustomList);
            request.ObjectID.ShouldBe("259709");
        }

        [Theory]
        [InlineData(null, "lists/259709/items")]
        [InlineData("yes", "lists/259709/items?allow_reorder=yes")]
        public void TestCustomListItemsAddPostRequest(string? allowReorder, string expectedURIPath)
        {
            var request = new CustomListItemsAddPostRequest { ListID = 259709, SimklCustomListItemsPost = ItemsPost, AllowReorder = allowReorder };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.CustomList);
            request.ObjectID.ShouldBe("259709");
        }

        [Fact]
        public void TestCustomListItemsRemovePostRequest()
        {
            var request = new CustomListItemsRemovePostRequest { ListID = 259709, SimklCustomListItemsPost = ItemsPost };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("lists/259709/items/remove", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.CustomList);
        }

        [Theory]
        [InlineData(null, "lists/favorites")]
        [InlineData("yes", "lists/favorites?allow_reorder=yes")]
        public void TestFavoritesAddPostRequest(string? allowReorder, string expectedURIPath)
        {
            var request = new FavoritesAddPostRequest { SimklCustomListItemsPost = ItemsPost, AllowReorder = allowReorder };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestFavoritesRemovePostRequest()
        {
            var request = new FavoritesRemovePostRequest { SimklCustomListItemsPost = ItemsPost };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("lists/favorites/remove", UriKind.Relative));
            request.Method.ShouldBe(HttpMethod.Post);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestCustomListPostRequestsValidateThrows()
        {
            Should.Throw<SimklRequestValidationException>(new CustomListCreatePostRequest { SimklCustomListPost = null! }.Validate);
            Should.Throw<SimklPostValidationException>(new CustomListCreatePostRequest { SimklCustomListPost = new SimklCustomListPost { Sort = [] } }.Validate);
            Should.Throw<SimklRequestValidationException>(new CustomListUpdatePostRequest { ListID = 0, SimklCustomListPost = ListPost }.Validate);
            Should.Throw<SimklRequestValidationException>(new CustomListUpdatePostRequest { ListID = 1, SimklCustomListPost = null! }.Validate);
            Should.Throw<SimklRequestValidationException>(new CustomListItemsAddPostRequest { ListID = 0, SimklCustomListItemsPost = ItemsPost }.Validate);
            Should.Throw<SimklPostValidationException>(new CustomListItemsAddPostRequest { ListID = 1, SimklCustomListItemsPost = new SimklCustomListItemsPost() }.Validate);
            Should.Throw<SimklRequestValidationException>(new CustomListItemsRemovePostRequest { ListID = 0, SimklCustomListItemsPost = ItemsPost }.Validate);
            Should.Throw<SimklRequestValidationException>(new FavoritesAddPostRequest { SimklCustomListItemsPost = null! }.Validate);
            Should.Throw<SimklPostValidationException>(new FavoritesRemovePostRequest { SimklCustomListItemsPost = new SimklCustomListItemsPost() }.Validate);
        }
    }
}
