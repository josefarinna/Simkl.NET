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
        public void TestSimklSearchFilePostToJson()
        {
            TestUtility.SerializeObject(new SimklSearchFilePost { File = "Dexter.S01E02.720p.HDTV.mkv" })
                .ShouldBe("""{"file":"Dexter.S01E02.720p.HDTV.mkv"}""");

            TestUtility.SerializeObject(new SimklSearchFilePost { File = "Movie.CD2.avi", Part = 2, Hash = "8e245d9679d31e12" })
                .ShouldBe("""{"file":"Movie.CD2.avi","part":2,"hash":"8e245d9679d31e12"}""");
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
