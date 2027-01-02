namespace SimklNET.Json.CustomLists
{
    public sealed class SimklCustomListPostTests
    {
        [Fact]
        public void TestSimklCustomListPostDefaultConstructor()
        {
            var post = new SimklCustomListPost();

            post.Name.ShouldBeNull();
            post.MediaType.ShouldBeNull();
            post.Privacy.ShouldBeNull();
            post.Description.ShouldBeNull();
            post.Note.ShouldBeNull();
            post.DisplayNumber.ShouldBeNull();
            post.Sort.ShouldBeNull();
            post.Tags.ShouldBeNull();
            post.PrivateTags.ShouldBeNull();
            post.Collaborators.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListPostSerialization()
        {
            var post = new SimklCustomListPost
            {
                Name = "Best of 2026",
                MediaType = SimklCustomListMediaType.Movies,
                Privacy = SimklCustomListPrivacy.Private,
                Description = new SimklCustomListDescription { ShortDescription = "Short", FullDescription = "" },
                Note = "note",
                DisplayNumber = true,
                Sort = ["rank", "desc"],
                Tags = ["drama"],
                PrivateTags = [],
                Collaborators = [new SimklCustomListCollaboratorPost { User = 42, Permissions = [SimklCustomListAccessRight.Add, SimklCustomListAccessRight.PublicNotes] }]
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("CustomLists/customlistpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklCustomListPostSerializationOmitsNullValues()
        {
            var post = new SimklCustomListPost { Name = "Best of 2026" };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("CustomLists/customlistpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklCustomListPostValidate()
        {
            Should.NotThrow(new SimklCustomListPost().Validate);
            Should.NotThrow(new SimklCustomListPost { Name = new string('a', 255), Sort = ["rank"], Tags = [new string('t', 100)] }.Validate);
            Should.NotThrow(new SimklCustomListPost { Description = new SimklCustomListDescription { ShortDescription = new string('s', 140) } }.Validate);
            Should.NotThrow(new SimklCustomListPost { Description = new SimklCustomListDescription { FullDescription = "Full" } }.Validate);
            Should.NotThrow(new SimklCustomListPost { Collaborators = [new SimklCustomListCollaboratorPost { User = 1 }] }.Validate);
        }

        [Fact]
        public void TestSimklCustomListPostValidateThrowsPostValidationException()
        {
            SimklCustomListPost[] invalidPosts =
            [
                new SimklCustomListPost { Name = new string('a', 256) },
                new SimklCustomListPost { Description = new SimklCustomListDescription { ShortDescription = new string('s', 141) } },
                new SimklCustomListPost { Sort = [] },
                new SimklCustomListPost { Sort = ["rank", "asc", "x"] },
                new SimklCustomListPost { Sort = [" "] },
                new SimklCustomListPost { Tags = [.. Enumerable.Range(0, 21).Select(index => $"tag{index}")] },
                new SimklCustomListPost { Tags = [new string('t', 101)] },
                new SimklCustomListPost { PrivateTags = [""] },
                new SimklCustomListPost { Collaborators = [.. Enumerable.Range(1, 11).Select(index => new SimklCustomListCollaboratorPost { User = (uint)index })] },
                new SimklCustomListPost { Collaborators = [new SimklCustomListCollaboratorPost()] }
            ];

            foreach (SimklCustomListPost post in invalidPosts)
                Should.Throw<SimklPostValidationException>(post.Validate);
        }
    }
}
