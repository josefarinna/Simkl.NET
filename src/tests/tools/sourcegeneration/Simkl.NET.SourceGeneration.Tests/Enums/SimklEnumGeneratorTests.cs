namespace SimklNET.SourceGeneration.Enums
{
    public sealed class SimklEnumGeneratorTests
    {
        [Fact]
        public Task TestGeneratesEnumExtensions()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumTests", source, customFilename: nameof(TestGeneratesEnumExtensions));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithSupportNumberDeserialization()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(SupportNumberDeserialization = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumSupportNumberDeserializationTests", source, customFilename: nameof(TestGeneratesEnumExtensionsWithSupportNumberDeserialization));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithCustomJsonSeparator()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(JsonSeparator = " ")]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumCustomJsonSeparatorTests", source, customFilename: nameof(TestGeneratesEnumExtensionsWithCustomJsonSeparator));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithEmptyCustomJsonSeparator()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(JsonSeparator = "")]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumEmptyCustomJsonSeparatorTests", source, customFilename: nameof(TestGeneratesEnumExtensionsWithEmptyCustomJsonSeparator));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithCustomEnumMember()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberTests", source, customFilename: nameof(TestGeneratesEnumExtensionsWithCustomEnumMember));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithEmptyCustomEnumMember()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        Unspecified,

                        [SimklEnumMember()]
                        ValueOne,

                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EmptyEnumMemberTests", source, customFilename: nameof(TestGeneratesEnumExtensionsWithEmptyCustomEnumMember));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithCustomEnumMemberEmptyJsonValue()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        Unspecified,

                        [SimklEnumMember(JsonValue = "")]
                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberEmptyJsonValueTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithCustomEnumMemberEmptyJsonValue));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithCustomEnumMemberEmptyDisplayName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        Unspecified,

                        [SimklEnumMember(JsonValue = "first_value")]
                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberEmptyDisplayNameTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithCustomEnumMemberEmptyDisplayName));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithCustomEnumMemberNullJsonValueDiagnostics()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        Unspecified,

                        [SimklEnumMember(JsonValue = null)]
                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberNullJsonValueDiagnosticsTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithCustomEnumMemberNullJsonValueDiagnostics));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithCustomEnumMemberNullDisplayNameDiagnostics()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        Unspecified,

                        [SimklEnumMember(JsonValue = "first_value")]
                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = null)]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberNullDisplayNameDiagnosticsTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithCustomEnumMemberNullDisplayNameDiagnostics));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMember()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true, HasQuerySupport = true, QueryName = "testenum")]
                    public enum TestEnum
                    {
                        Unspecified,

                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberPathQueryEnumMemberTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMember));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMemberURI()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true, HasQuerySupport = true, QueryName = "testenum")]
                    public enum TestEnum
                    {
                        Unspecified,
                
                        [SimklEnumMember(UriValue = "first_value_uri")]
                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberPathQueryEnumMemberURITests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMemberURI));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMemberAndFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true, HasQuerySupport = true, QueryName = "testenum")]
                    [Flags]
                    public enum TestEnum
                    {
                        Unspecified,

                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberPathQueryEnumMemberFlagsTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMemberAndFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMemberURIAndFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(HasPathSupport = true, HasQuerySupport = true, QueryName = "testenum")]
                    [Flags]
                    public enum TestEnum
                    {
                        Unspecified,
                
                        [SimklEnumMember(UriValue = "first_value_uri")]
                        ValueOne,

                        [SimklEnumMember(JsonValue = "second_value", DisplayName = "Value Nr. 2")]
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumMemberPathQueryEnumMemberURIFlagsTests", source,
                customFilename: nameof(TestGeneratesEnumExtensionsWithPathAndQueryAndCustomEnumMemberURIAndFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesEnumExtensionsWithNoneMember()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum]
                    public enum TestEnum
                    {
                        None,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/Enum",
                "SourceGeneration.EnumNoneMemberTests", source, customFilename: nameof(TestGeneratesEnumExtensionsWithNoneMember));
        }
    }
}
