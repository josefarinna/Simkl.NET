namespace SimklNET.Json.Authentication
{
    public sealed class SimklAuthorizationPollPostTests
    {
        [Fact]
        public void TestSimklAuthorizationPollPostDefaultConstructor()
        {
            var post = new SimklAuthorizationPollPost();

            post.Device.ShouldBeNull();
            post.DeviceCode.ShouldBeNull();
            post.ClientID.ShouldBeNull();
            post.ClientSecret.ShouldBeNull();
        }

        [Fact]
        public void TestSimklAuthorizationPollPostCodeProperty()
        {
            var post = new SimklAuthorizationPollPost();

            // When Device is null, DeviceCode returns the manually set value
            post.DeviceCode = "customCode";
            post.DeviceCode.ShouldBe("customCode");

            // When Device is set, DeviceCode returns Device.DeviceCode
            post.Device = new SimklDevice
            {
                DeviceCode = TestConstants.MockDeviceCode
            };
            post.DeviceCode.ShouldBe(TestConstants.MockDeviceCode);

            // When Device is cleared, DeviceCode returns the backing field value
            post.Device = null;
            post.DeviceCode.ShouldBe("customCode");
        }

        [Fact]
        public void TestSimklAuthorizationPollPostValidateSuccess()
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = new SimklDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUri = TestConstants.DeviceVerificationUri,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldNotThrow();
        }

        [Fact]
        public void TestSimklAuthorizationPollPostValidateThrowsExceptionWhenDeviceIsNull()
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = null!,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSimklAuthorizationPollPostValidateThrowsExceptionWhenDeviceIsExpiredUnused()
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = new SimklDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUri = TestConstants.DeviceVerificationUri,
                    ExpiresIn = 0,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSimklAuthorizationPollPostValidateThrowsExceptionWhenDeviceIsInvalid()
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = new SimklDevice
                {
                    DeviceCode = "",
                    UserCode = TestConstants.MockUserCode,
                    VerificationUri = TestConstants.DeviceVerificationUri,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("client id with spaces")]
        public void TestSimklAuthorizationPollPostValidateThrowsExceptionWhenClientIDIsInvalid(string? clientId)
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = new SimklDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUri = TestConstants.DeviceVerificationUri,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = clientId,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<ArgumentException>();
        }

        [Fact]
        public void TestSimklAuthorizationPollPostValidateSuccessWithoutClientSecret()
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = new SimklDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUri = TestConstants.DeviceVerificationUri,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = null
            };

            Action act = () => post.Validate();
            act.ShouldNotThrow();
        }

        [Fact]
        public void TestSimklAuthorizationPollPostSerializationOmitsNullClientSecret()
        {
            var post = new SimklAuthorizationPollPost
            {
                DeviceCode = TestConstants.MockDeviceCode,
                ClientID = TestConstants.ClientID,
                ClientSecret = null
            };

            string json = TestUtility.SerializeObject(post);

            json.ShouldContain("\"grant_type\":\"urn:ietf:params:oauth:grant-type:device_code\"");
            json.ShouldContain("\"device_code\"");
            json.ShouldContain("\"client_id\"");
            json.ShouldNotContain("client_secret");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("client secret with spaces")]
        public void TestSimklAuthorizationPollPostValidateThrowsExceptionWhenClientSecretIsInvalid(string? clientSecret)
        {
            var post = new SimklAuthorizationPollPost
            {
                Device = new SimklDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUri = TestConstants.DeviceVerificationUri,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = clientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<ArgumentException>();
        }
    }
}

