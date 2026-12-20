namespace SimklNET
{
    // The exceptions are the same on all target frameworks, with the name of the argument and the message.
    public sealed class ArgumentValidatorTests
    {
        private const string Message = "client ID not valid";

        [Fact]
        public void TestThrowIfNullNamesArgument()
        {
            object? context = null;

            Should.Throw<ArgumentNullException>(() => ArgumentValidator.ThrowIfNull(context)).ParamName.ShouldBe("context");
            Should.NotThrow(() => ArgumentValidator.ThrowIfNull(new object()));
        }

        [Fact]
        public void TestThrowIfNullOrWhiteSpaceThrowsArgumentNullException()
        {
            string? clientID = null;

            ArgumentNullException exception = Should.Throw<ArgumentNullException>(() => ArgumentValidator.ThrowIfNullOrWhiteSpace(clientID, Message));
            exception.ParamName.ShouldBe("clientID");
            exception.Message.ShouldStartWith(Message);
        }

        [Theory]
        [InlineData("", false)]
        [InlineData("   ", false)]
        [InlineData("client id", true)]
        [InlineData("client\tid", true)]
        public void TestThrowIfNullOrWhiteSpaceThrowsArgumentException(string clientID, bool checkSpaces)
        {
            ArgumentException exception = Should.Throw<ArgumentException>(() => ArgumentValidator.ThrowIfNullOrWhiteSpace(clientID, Message, checkSpaces));
            exception.ShouldNotBeOfType<ArgumentNullException>();
            exception.ParamName.ShouldBe("clientID");
            exception.Message.ShouldStartWith(Message);
        }

        [Theory]
        [InlineData("clientid", false)]
        [InlineData("client id", false)]
        [InlineData("clientid", true)]
        public void TestThrowIfNullOrWhiteSpaceAcceptsValue(string clientID, bool checkSpaces)
            => Should.NotThrow(() => ArgumentValidator.ThrowIfNullOrWhiteSpace(clientID, Message, checkSpaces));

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("client secret")]
        public void TestThrowIfProvidedAndInvalidThrowsArgumentException(string clientSecret)
        {
            ArgumentException exception = Should.Throw<ArgumentException>(() => ArgumentValidator.ThrowIfProvidedAndInvalid(clientSecret, Message));
            exception.ParamName.ShouldBe("clientSecret");
            exception.Message.ShouldStartWith(Message);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("clientsecret")]
        public void TestThrowIfProvidedAndInvalidAcceptsValue(string? clientSecret)
            => Should.NotThrow(() => ArgumentValidator.ThrowIfProvidedAndInvalid(clientSecret, Message));
    }
}