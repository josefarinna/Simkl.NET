namespace SimklNET.SourceGeneration.Enums
{
    public sealed class SimklPathParameterEnumGeneratorTests
    {
        [Fact]
        public Task TestGeneratesPathParameterEnumExtensions()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterEnumTests", source, customFilename: nameof(TestGeneratesPathParameterEnumExtensions));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    [Flags]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterFlagsEnumTests", source,
                customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithCustomEnumMember()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                
                        [SimklEnumMember(JsonValue = "first_value")]
                        ValueOne,
                
                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterEnumMemberTests", source,
                customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithCustomEnumMember));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithCustomEnumMemberURI()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                
                        [SimklEnumMember(JsonValue = "first_value", UriValue = "first_value_uri")]
                        ValueOne,
                
                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2", UriValue = "second_value_uri")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterEnumMemberURITests", source,
                customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithCustomEnumMemberURI));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithCustomEnumMemberURIAndFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    [Flags]
                    public enum TestEnum
                    {
                        Unspecified,
                
                        [SimklEnumMember(JsonValue = "first_value", UriValue = "first_value_uri")]
                        ValueOne,
                
                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2", UriValue = "second_value_uri")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterEnumMemberURIAndFlagsTests", source,
                customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithCustomEnumMemberURIAndFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithQuerySupport()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true, HasPathSupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterQueryEnumTests", source,
                customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithQuerySupport));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithQuerySupportAndFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true, HasPathSupport = true)]
                    [Flags]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterQueryFlagsEnumTests", source,
                customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithQuerySupportAndFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithNoneMember()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    public enum TestEnum
                    {
                        None,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterNoneEnumTests", source, customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithNoneMember));
        }

        [Fact]
        public Task TestGeneratesPathParameterEnumExtensionsWithoutInvalidValueMember()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true)]
                    public enum TestEnum
                    {
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/ParameterEnum",
                "SourceGeneration.PathParameterNoInvalidValueEnumTests", source, customFilename: nameof(TestGeneratesPathParameterEnumExtensionsWithoutInvalidValueMember));
        }
    }
}
