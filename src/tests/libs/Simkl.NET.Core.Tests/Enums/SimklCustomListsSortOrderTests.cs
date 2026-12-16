using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCustomListsSortOrderTests
    {
        [Fact]
        public void TestSimklCustomListsSortOrderToJson()
        {
            SimklCustomListsSortOrder.Unspecified.ToJson().ShouldBeNull();
            SimklCustomListsSortOrder.Updated.ToJson().ShouldBe("updated");
            SimklCustomListsSortOrder.UpdatedInfo.ToJson().ShouldBe("updated_info");
            SimklCustomListsSortOrder.UpdatedItems.ToJson().ShouldBe("updated_items");
            SimklCustomListsSortOrder.Created.ToJson().ShouldBe("created");
            SimklCustomListsSortOrder.Name.ToJson().ShouldBe("name");
            SimklCustomListsSortOrder.Likes.ToJson().ShouldBe("likes");
            SimklCustomListsSortOrder.Followers.ToJson().ShouldBe("followers");
            SimklCustomListsSortOrder.Comments.ToJson().ShouldBe("comments");
            SimklCustomListsSortOrder.Items.ToJson().ShouldBe("items");
            SimklCustomListsSortOrder.Suggested.ToJson().ShouldBe("suggested");
            SimklCustomListsSortOrder.Popularity.ToJson().ShouldBe("popularity");
            SimklCustomListsSortOrder.Revenue.ToJson().ShouldBe("revenue");
            SimklCustomListsSortOrder.Trending.ToJson().ShouldBe("trending");
            ((SimklCustomListsSortOrder)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListsSortOrderFromJson()
        {
            "updated".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Updated);
            "updated_info".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.UpdatedInfo);
            "updated_items".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.UpdatedItems);
            "created".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Created);
            "name".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Name);
            "likes".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Likes);
            "followers".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Followers);
            "comments".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Comments);
            "items".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Items);
            "suggested".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Suggested);
            "popularity".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Popularity);
            "revenue".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Revenue);
            "trending".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Trending);

            string? nullValue = null;
            nullValue.ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Unspecified);
            "invalid".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Unspecified);
            "".ToSimklCustomListsSortOrder().ShouldBe(SimklCustomListsSortOrder.Unspecified);
        }

        [Fact]
        public void TestSimklCustomListsSortOrderDisplayName()
        {
            SimklCustomListsSortOrder.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCustomListsSortOrder.Updated.DisplayName().ShouldBe("Updated");
            SimklCustomListsSortOrder.UpdatedInfo.DisplayName().ShouldBe("Updated Info");
            SimklCustomListsSortOrder.UpdatedItems.DisplayName().ShouldBe("Updated Items");
            SimklCustomListsSortOrder.Created.DisplayName().ShouldBe("Created");
            SimklCustomListsSortOrder.Name.DisplayName().ShouldBe("Name");
            SimklCustomListsSortOrder.Likes.DisplayName().ShouldBe("Likes");
            SimklCustomListsSortOrder.Followers.DisplayName().ShouldBe("Followers");
            SimklCustomListsSortOrder.Comments.DisplayName().ShouldBe("Comments");
            SimklCustomListsSortOrder.Items.DisplayName().ShouldBe("Items");
            SimklCustomListsSortOrder.Suggested.DisplayName().ShouldBe("Suggested");
            SimklCustomListsSortOrder.Popularity.DisplayName().ShouldBe("Popularity");
            SimklCustomListsSortOrder.Revenue.DisplayName().ShouldBe("Revenue");
            SimklCustomListsSortOrder.Trending.DisplayName().ShouldBe("Trending");
            ((SimklCustomListsSortOrder)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCustomListsSortOrderToURI()
        {
            SimklCustomListsSortOrder.Updated.ToURI().ShouldBe("updated");
            SimklCustomListsSortOrder.UpdatedInfo.ToURI().ShouldBe("updated_info");
            SimklCustomListsSortOrder.UpdatedItems.ToURI().ShouldBe("updated_items");
            SimklCustomListsSortOrder.Created.ToURI().ShouldBe("created");
            SimklCustomListsSortOrder.Name.ToURI().ShouldBe("name");
            SimklCustomListsSortOrder.Likes.ToURI().ShouldBe("likes");
            SimklCustomListsSortOrder.Followers.ToURI().ShouldBe("followers");
            SimklCustomListsSortOrder.Comments.ToURI().ShouldBe("comments");
            SimklCustomListsSortOrder.Items.ToURI().ShouldBe("items");
            SimklCustomListsSortOrder.Suggested.ToURI().ShouldBe("suggested");
            SimklCustomListsSortOrder.Popularity.ToURI().ShouldBe("popularity");
            SimklCustomListsSortOrder.Revenue.ToURI().ShouldBe("revenue");
            SimklCustomListsSortOrder.Trending.ToURI().ShouldBe("trending");
        }

        [Fact]
        public void TestSimklCustomListsSortOrderAsQuery()
        {
            SimklCustomListsSortOrder.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklCustomListsSortOrder.Updated.AsQuery().ShouldBe("sort=updated");
            SimklCustomListsSortOrder.Trending.AsQuery().ShouldBe("sort=trending");
        }

        [Fact]
        public void TestSimklCustomListsSortOrderJsonConverter()
        {
            var converter = new SimklCustomListsSortOrderJsonConverter();
            converter.CanConvert(typeof(SimklCustomListsSortOrder)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCustomListsSortOrder.Trending, options).ShouldBe("\"trending\"");
            JsonSerializer.Deserialize<SimklCustomListsSortOrder>("\"trending\"", options).ShouldBe(SimklCustomListsSortOrder.Trending);
            JsonSerializer.Deserialize<SimklCustomListsSortOrder>("\"\"", options).ShouldBe(SimklCustomListsSortOrder.Unspecified);
        }
    }
}
