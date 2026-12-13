namespace SimklNET.Json.Authentication
{
    public sealed class SimklDevicePostTests
    {
        [Fact]
        public void TestSimklDevicePostDefaultConstructor()
        {
            var post = new SimklDevicePost();

            post.ClientID.ShouldBeNull();
            post.Scope.ShouldBeNull();
        }

        [Fact]
        public void TestSimklDevicePostToJson()
        {
            var post = new SimklDevicePost
            {
                ClientID = "clientID",
                Scope = SimklAccessScope.ReadWrite
            };

            TestUtility.SerializeObject(post).ShouldBe("""{"client_id":"clientID","scope":"media:read media:write"}""");
        }

        [Fact]
        public void TestSimklDevicePostValidate()
        {
            var post = new SimklDevicePost
            {
                ClientID = "clientID"
            };

            // Valid post
            Action act = () => post.Validate();
            act.ShouldNotThrow();

            // ClientID validation
            post.ClientID = null;
            act.ShouldThrow<ArgumentException>();

            post.ClientID = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "   ";
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "clientID with spaces";
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "clientID";
            act.ShouldNotThrow();

            // Scope validation
            post.Scope = SimklAccessScope.Read;
            act.ShouldNotThrow();

            post.Scope = SimklAccessScope.Unspecified;
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}
