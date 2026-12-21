namespace SimklNET.Json.Authentication
{
    public sealed class SimklDeviceTests
    {
        [Fact]
        public void TestSimklDeviceConstructor()
        {
            var device = new SimklDevice();

            device.DeviceCode.ShouldBeNull();
            device.UserCode.ShouldBeNull();
            device.VerificationUri.ShouldBeNull();
            device.VerificationUriComplete.ShouldBeNull();
            device.ExpiresIn.ShouldBeNull();
            device.ExpiresInSeconds.ShouldBe(0U);
            device.Interval.ShouldBeNull();
            device.IntervalInSeconds.ShouldBe(0U);
            device.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            device.IsValid.ShouldBeFalse();
            device.IsExpiredUnused.ShouldBeTrue();
        }

        [Fact]
        public async Task TestSimklDeviceFromJson()
        {
            SimklDevice? device = await TestUtility.DeserializeJsonAsync<SimklDevice>("Authentication\\device.json");

            device.ShouldNotBeNull();

            device.DeviceCode.ShouldBe(TestConstants.MockDeviceCode);
            device.UserCode.ShouldBe(TestConstants.MockUserCode);
            device.VerificationUri.ShouldBe(TestConstants.DeviceVerificationUri);
            device.VerificationUriComplete.ShouldBe(TestConstants.DeviceVerificationUriComplete);
            device.ExpiresIn.ShouldBe(TestConstants.DeviceExpiresIn);
            device.ExpiresInSeconds.ShouldBe(TestConstants.DeviceExpiresIn);
            device.Interval.ShouldBe(TestConstants.DeviceInterval);
            device.IntervalInSeconds.ShouldBe(TestConstants.DeviceInterval);
            device.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            device.IsValid.ShouldBeTrue();
            device.IsExpiredUnused.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklDeviceIsValid()
        {
            var device = new SimklDevice();

            device.IsValid.ShouldBeFalse();

            device.DeviceCode = "deviceCode";
            device.IsValid.ShouldBeFalse();

            device.UserCode = "userCode";
            device.IsValid.ShouldBeFalse();

            device.VerificationUri = "verificationUri";
            device.IsValid.ShouldBeFalse();

            device.Interval = 1;
            device.IsValid.ShouldBeFalse();

            device.ExpiresIn = 600;
            device.IsExpiredUnused.ShouldBeFalse();
            device.IsValid.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklDeviceIsExpiredUnused()
        {
            var device = new SimklDevice();

            device.IsExpiredUnused.ShouldBeTrue();

            device.ExpiresIn = 600;
            device.IsExpiredUnused.ShouldBeFalse();
        }

        [Fact]
        public void TestSimklDeviceToString()
        {
            var device = new SimklDevice();

            device.ToString().ShouldBe("no valid device code (expired unused)");

            device.DeviceCode = "deviceCode";
            device.UserCode = "userCode";
            device.VerificationUri = TestConstants.DeviceVerificationUri;
            device.Interval = 5;
            device.ToString().ShouldBe("no valid device code (expired unused)");

            device.ExpiresIn = 600;
            device.IsExpiredUnused.ShouldBeFalse();
            device.ToString().ShouldBe($"{device.UserCode} (valid until {device.CreatedAt.AddSeconds(device.ExpiresInSeconds)})");
        }

        // A derived record prints the members of the base record with its PrintMembers, which must not show the device code.
        [Fact]
        public void TestSimklDeviceDerivedRecordToStringRedactsDeviceCode()
        {
            var device = new DerivedDevice
            {
                DeviceCode = "deviceCode",
                UserCode = "userCode",
                VerificationUri = TestConstants.DeviceVerificationUri,
                VerificationUriComplete = TestConstants.DeviceVerificationUri + "?code=userCode",
                ExpiresIn = 600,
                Interval = 5,
                Name = "custom"
            };

            device.ToString().ShouldBe($"DerivedDevice {{ DeviceCode = ***, UserCode = userCode, VerificationUri = {TestConstants.DeviceVerificationUri}, "
                + $"VerificationUriComplete = {TestConstants.DeviceVerificationUri}?code=userCode, ExpiresIn = 600, Interval = 5, "
                + $"CreatedAt = {device.CreatedAt}, Name = custom }}");
        }

        private sealed record class DerivedDevice : SimklDevice
        {
            public string? Name { get; set; }
        }
    }
}
