namespace SimklNET.Contexts
{
    public class SimklContextTests
    {
        private const string ClientID = "clientID";
        private const string ClientSecret = "clientSecret";

        // The context is only used through SimklClient: a context alone can't get an authorization.
        [Fact]
        public void TestContextsAndModulesCannotBeCreatedOutsideTheLibrary()
        {
            typeof(SimklContext).IsPublic.ShouldBeFalse();
            typeof(SimklDefaultContext).IsPublic.ShouldBeFalse();
            typeof(SimklClient).Assembly.GetType("SimklNET.BaseModule").ShouldBeNull();

            Type[] moduleTypes = [.. typeof(SimklClient).GetProperties().Select(property => property.PropertyType).Where(type => type.Name.EndsWith("Module", StringComparison.Ordinal))];

            moduleTypes.Length.ShouldBe(15);

            foreach (Type moduleType in moduleTypes)
            {
                moduleType.IsPublic.ShouldBeTrue();
                moduleType.BaseType.ShouldBe(typeof(object));
                moduleType.GetConstructors().ShouldBeEmpty();
            }
        }
        [Fact]
        public void TestSimklContextWithClientIDAndSecret()
        {
            var context = new SimklDefaultContext(ClientID, ClientSecret, null);

            context.ID.ShouldNotBeNullOrEmpty();
            context.ClientID.ShouldBe(ClientID);
            context.ClientSecret.ShouldBe(ClientSecret);
            context.Authorization.ShouldBeNull();
        }

        [Fact]
        public void TestSimklContextHasCorrectBaseUri()
        {
            var context = new SimklDefaultContext(ClientID, ClientSecret, null);

            context.BaseUri.AbsoluteUri.ShouldBe("https://api.simkl.com/");
        }

        [Fact]
        public void TestSimklContextHasCorrectBaseAuthorizationUri()
        {
            var context = new SimklDefaultContext(ClientID, ClientSecret, null);

            context.BaseAuthorizationUri.AbsoluteUri.ShouldBe("https://simkl.com/");
        }

        [Fact]
        public void TestSimklContextHasCorrectBaseDataUri()
        {
            var context = new SimklDefaultContext(ClientID, ClientSecret, null);

            context.BaseDataUri.AbsoluteUri.ShouldBe("https://data.simkl.in/");
        }

        [Fact]
        public void TestSimklContextHasModules()
        {
            var context = new SimklDefaultContext(ClientID, ClientSecret, null);

            context.Auth.ShouldNotBeNull();
            context.Sync.ShouldNotBeNull();
            context.Trending.ShouldNotBeNull();
            context.Calendar.ShouldNotBeNull();
            context.Redirect.ShouldNotBeNull();
            context.Scrobble.ShouldNotBeNull();
            context.Playback.ShouldNotBeNull();
            context.Search.ShouldNotBeNull();
            context.CustomLists.ShouldNotBeNull();
            context.Ratings.ShouldNotBeNull();
            context.Users.ShouldNotBeNull();
            context.Changes.ShouldNotBeNull();
            context.TV.ShouldNotBeNull();
            context.Anime.ShouldNotBeNull();
            context.Movies.ShouldNotBeNull();
        }

        [Fact]
        public void TestSimklContextCreate()
        {
            var context = SimklContext.Create(ClientID, ClientSecret);

            context.ShouldNotBeNull();
            context.ShouldBeOfType<SimklDefaultContext>();
            context.ID.ShouldNotBeNullOrEmpty();
            context.ClientID.ShouldBe(ClientID);
            context.ClientSecret.ShouldBe(ClientSecret);
            context.BaseUri.AbsoluteUri.ShouldBe("https://api.simkl.com/");
            context.BaseAuthorizationUri.AbsoluteUri.ShouldBe("https://simkl.com/");
        }

        [Fact]
        public void TestSimklContextCreateWithUserAgent()
        {
            const string customUserAgent = "CustomUserAgent/1.0";
            var context = SimklContext.Create(ClientID, ClientSecret, customUserAgent);

            context.ShouldNotBeNull();
            context.ShouldBeOfType<SimklDefaultContext>();
            context.ClientID.ShouldBe(ClientID);
            context.ClientSecret.ShouldBe(ClientSecret);
            context.UserAgent.ShouldBe(customUserAgent);
        }

        [Fact]
        public void TestSimklContextInvalidClientID()
        {
            Action act = () => _ = new SimklDefaultContext(string.Empty, ClientSecret, null);
            act.ShouldThrow<ArgumentException>();

            act = () => _ = new SimklDefaultContext("    ", ClientSecret, null);
            act.ShouldThrow<ArgumentException>();

            act = () => _ = new SimklDefaultContext(" id ", ClientSecret, null);
            act.ShouldThrow<ArgumentException>();
        }

        [Fact]
        public void TestSimklContextInvalidClientSecret()
        {
            Action act = () => _ = new SimklDefaultContext(ClientID, string.Empty, null);
            act.ShouldThrow<ArgumentException>();

            act = () => _ = new SimklDefaultContext(ClientID, "        ", null);
            act.ShouldThrow<ArgumentException>();

            act = () => _ = new SimklDefaultContext(ClientID, " secret ", null);
            act.ShouldThrow<ArgumentException>();
        }
    }
}

