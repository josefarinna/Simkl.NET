using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCustomListAccessRightTests
    {
        [Fact]
        public void TestSimklCustomListAccessRightToJson()
        {
            SimklCustomListAccessRight.Unspecified.ToJson().ShouldBeNull();
            SimklCustomListAccessRight.Full.ToJson().ShouldBe("full");
            SimklCustomListAccessRight.Privacy.ToJson().ShouldBe("privacy");
            SimklCustomListAccessRight.ListType.ToJson().ShouldBe("list_type");
            SimklCustomListAccessRight.DefaultSort.ToJson().ShouldBe("default_sort");
            SimklCustomListAccessRight.Title.ToJson().ShouldBe("title");
            SimklCustomListAccessRight.Description.ToJson().ShouldBe("description");
            SimklCustomListAccessRight.PublicTags.ToJson().ShouldBe("public_tags");
            SimklCustomListAccessRight.PrivateTags.ToJson().ShouldBe("private_tags");
            SimklCustomListAccessRight.Background.ToJson().ShouldBe("background");
            SimklCustomListAccessRight.Add.ToJson().ShouldBe("add");
            SimklCustomListAccessRight.Suggest.ToJson().ShouldBe("suggest");
            SimklCustomListAccessRight.Delete.ToJson().ShouldBe("delete");
            SimklCustomListAccessRight.Rearrange.ToJson().ShouldBe("rearrange");
            SimklCustomListAccessRight.Import.ToJson().ShouldBe("import");
            SimklCustomListAccessRight.PublicNotes.ToJson().ShouldBe("public_notes");
            SimklCustomListAccessRight.ReadPrivateNotes.ToJson().ShouldBe("read_private_notes");
            SimklCustomListAccessRight.EditPrivateNotes.ToJson().ShouldBe("edit_private_notes");
            SimklCustomListAccessRight.Comments.ToJson().ShouldBe("comments");
            ((SimklCustomListAccessRight)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListAccessRightFromJson()
        {
            "full".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Full);
            "privacy".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Privacy);
            "list_type".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.ListType);
            "default_sort".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.DefaultSort);
            "title".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Title);
            "description".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Description);
            "public_tags".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.PublicTags);
            "private_tags".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.PrivateTags);
            "background".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Background);
            "add".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Add);
            "suggest".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Suggest);
            "delete".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Delete);
            "rearrange".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Rearrange);
            "import".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Import);
            "public_notes".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.PublicNotes);
            "read_private_notes".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.ReadPrivateNotes);
            "edit_private_notes".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.EditPrivateNotes);
            "comments".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Comments);

            string? nullValue = null;
            nullValue.ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Unspecified);
            "invalid".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Unspecified);
            "".ToSimklCustomListAccessRight().ShouldBe(SimklCustomListAccessRight.Unspecified);
        }

        [Fact]
        public void TestSimklCustomListAccessRightDisplayName()
        {
            SimklCustomListAccessRight.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCustomListAccessRight.Full.DisplayName().ShouldBe("Full");
            SimklCustomListAccessRight.Privacy.DisplayName().ShouldBe("Privacy");
            SimklCustomListAccessRight.ListType.DisplayName().ShouldBe("List Type");
            SimklCustomListAccessRight.DefaultSort.DisplayName().ShouldBe("Default Sort");
            SimklCustomListAccessRight.Title.DisplayName().ShouldBe("Title");
            SimklCustomListAccessRight.Description.DisplayName().ShouldBe("Description");
            SimklCustomListAccessRight.PublicTags.DisplayName().ShouldBe("Public Tags");
            SimklCustomListAccessRight.PrivateTags.DisplayName().ShouldBe("Private Tags");
            SimklCustomListAccessRight.Background.DisplayName().ShouldBe("Background");
            SimklCustomListAccessRight.Add.DisplayName().ShouldBe("Add");
            SimklCustomListAccessRight.Suggest.DisplayName().ShouldBe("Suggest");
            SimklCustomListAccessRight.Delete.DisplayName().ShouldBe("Delete");
            SimklCustomListAccessRight.Rearrange.DisplayName().ShouldBe("Rearrange");
            SimklCustomListAccessRight.Import.DisplayName().ShouldBe("Import");
            SimklCustomListAccessRight.PublicNotes.DisplayName().ShouldBe("Public Notes");
            SimklCustomListAccessRight.ReadPrivateNotes.DisplayName().ShouldBe("Read Private Notes");
            SimklCustomListAccessRight.EditPrivateNotes.DisplayName().ShouldBe("Edit Private Notes");
            SimklCustomListAccessRight.Comments.DisplayName().ShouldBe("Comments");
            ((SimklCustomListAccessRight)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCustomListAccessRightJsonConverter()
        {
            var converter = new SimklCustomListAccessRightJsonConverter();
            converter.CanConvert(typeof(SimklCustomListAccessRight)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCustomListAccessRight.Comments, options).ShouldBe("\"comments\"");
            JsonSerializer.Deserialize<SimklCustomListAccessRight>("\"comments\"", options).ShouldBe(SimklCustomListAccessRight.Comments);
            JsonSerializer.Deserialize<SimklCustomListAccessRight>("\"\"", options).ShouldBe(SimklCustomListAccessRight.Unspecified);
        }
    }
}
