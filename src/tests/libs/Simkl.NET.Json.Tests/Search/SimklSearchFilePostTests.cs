namespace SimklNET.Json.Search
{
    public sealed class SimklSearchFilePostTests
    {
        [Fact]
        public void TestSimklSearchFilePostDefaultConstructor()
        {
            var post = new SimklSearchFilePost();

            post.File.ShouldBeNull();
            post.Part.ShouldBeNull();
            post.Hash.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSearchFilePostSerialization()
        {
            var post = new SimklSearchFilePost { File = "Movie.CD2.avi", Part = 2, Hash = "8e245d9679d31e12" };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Search\\searchfilepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklSearchFilePostSerializationOmitsNullValues()
        {
            var post = new SimklSearchFilePost { File = "Dexter.S01E02.720p.HDTV.mkv" };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Search\\searchfilepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklSearchFilePostValidate()
        {
            Should.NotThrow(new SimklSearchFilePost { File = "Inception.2010.mkv" }.Validate);
            Should.NotThrow(new SimklSearchFilePost { File = "Inception.2010.mkv", Part = 1 }.Validate);

            Should.Throw<SimklPostValidationException>(new SimklSearchFilePost().Validate);
            Should.Throw<SimklPostValidationException>(new SimklSearchFilePost { File = " " }.Validate);
            Should.Throw<SimklPostValidationException>(new SimklSearchFilePost { File = "Inception.2010.mkv", Part = 0 }.Validate);
        }
    }
}
