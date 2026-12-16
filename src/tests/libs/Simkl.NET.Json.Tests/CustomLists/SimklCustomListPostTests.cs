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
        public void TestSimklCustomListPostToJson()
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

            TestUtility.SerializeObject(post).ShouldBe("""{"name":"Best of 2026","media_type":"movies","privacy":"private","description":{"short":"Short","full":""},"note":"note","display_number":true,"sort":["rank","desc"],"tags":["drama"],"private_tags":[],"collaborators":[{"user":42,"permissions":["add","public_notes"]}]}""");

            TestUtility.SerializeObject(new SimklCustomListPost { Name = "Renamed" }).ShouldBe("""{"name":"Renamed"}""");
        }

        [Fact]
        public void TestSimklCustomListPostValidate()
        {
            Should.NotThrow(new SimklCustomListPost().Validate);
            Should.NotThrow(new SimklCustomListPost { Name = new string('a', 255), Sort = ["rank"], Tags = [new string('t', 100)] }.Validate);
            Should.NotThrow(new SimklCustomListPost { Description = new SimklCustomListDescription { ShortDescription = new string('s', 140) } }.Validate);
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
