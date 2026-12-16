#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.CustomLists
{
    public sealed class CustomListGetRequestsTests
    {
        [Theory]
        [InlineData(null, null, null, null, null, "lists/259709")]
        [InlineData("rank", null, null, null, null, "lists/259709?sort=rank")]
        [InlineData(null, SimklSortDirection.Ascending, null, null, null, "lists/259709?direction=asc")]
        [InlineData(null, null, "full", null, null, "lists/259709?extended=full")]
        [InlineData(null, null, null, 2U, null, "lists/259709?page=2")]
        [InlineData(null, null, null, null, 10U, "lists/259709?limit=10")]
        [InlineData("user-rating", SimklSortDirection.Descending, "full", 2U, 10U, "lists/259709?sort=user-rating&direction=desc&extended=full&page=2&limit=10")]
        public void TestCustomListGetRequestHasValidURIPath(string? sort, SimklSortDirection? direction, string? extended, uint? page, uint? limit, string expectedURIPath)
        {
            var request = new CustomListGetRequest { ListID = 259709, Sort = sort, Direction = direction, Extended = extended, Page = page, Limit = limit };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestCustomListGetRequestIsGetRequestWithOAuth()
        {
            var request = new CustomListGetRequest { ListID = 259709 };

            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.CustomList);
            request.ObjectID.ShouldBe("259709");
        }

        [Fact]
        public void TestCustomListGetRequestValidateThrowsWithZeroID()
            => Should.Throw<SimklRequestValidationException>(new CustomListGetRequest { ListID = 0 }.Validate);

        [Theory]
        [InlineData(null, null, null, null, null, null, "lists/user/8849")]
        [InlineData(SimklCustomListsSortOrder.Trending, null, null, null, null, null, "lists/user/8849?sort=trending")]
        [InlineData(null, SimklSortDirection.Ascending, null, null, null, null, "lists/user/8849?direction=asc")]
        [InlineData(null, null, "true", null, null, null, "lists/user/8849?followed=true")]
        [InlineData(null, null, null, "true", null, null, "lists/user/8849?collaborants=true")]
        [InlineData(null, null, null, null, 2U, null, "lists/user/8849?page=2")]
        [InlineData(null, null, null, null, null, 10U, "lists/user/8849?limit=10")]
        [InlineData(SimklCustomListsSortOrder.UpdatedItems, SimklSortDirection.Descending, "true", "true", 2U, 10U,
            "lists/user/8849?sort=updated_items&direction=desc&followed=true&collaborants=true&page=2&limit=10")]
        public void TestCustomListsUserGetRequestHasValidURIPath(SimklCustomListsSortOrder? sort, SimklSortDirection? direction, string? followed,
            string? collaborations, uint? page, uint? limit, string expectedURIPath)
        {
            var request = new CustomListsUserGetRequest
            {
                UserID = 8849,
                Sort = sort,
                Direction = direction,
                Followed = followed,
                Collaborations = collaborations,
                Page = page,
                Limit = limit
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestCustomListsUserGetRequestIsGetRequestWithOAuth()
        {
            var request = new CustomListsUserGetRequest { UserID = 8849 };

            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.User);
            request.ObjectID.ShouldBe("8849");
        }

        [Fact]
        public void TestCustomListsUserGetRequestValidateThrowsWithZeroID()
            => Should.Throw<SimklRequestValidationException>(new CustomListsUserGetRequest { UserID = 0 }.Validate);
    }
}
