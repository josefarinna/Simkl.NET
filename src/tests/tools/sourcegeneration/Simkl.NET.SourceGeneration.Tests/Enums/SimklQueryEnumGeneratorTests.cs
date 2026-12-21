namespace SimklNET.SourceGeneration.Enums
{
    public sealed class SimklQueryEnumGeneratorTests
    {
        [Fact]
        public Task TestGeneratesQueryEnumExtensions()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumTests", source, customFilename: nameof(TestGeneratesQueryEnumExtensions));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
                    [Flags]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumFlagsTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithFlagsAttribute));
        }

        // A combination of flags with its own member is not added to the values of its flags, but has its own values when the value
        // is exactly that combination.
        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCombinedFlagsMember()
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
                        Unspecified = 0,
                        ValueOne = 1,
                        ValueTwo = 2,
                        Both = ValueOne | ValueTwo,
                        ValueThree = 4
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumCombinedFlagsTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCombinedFlagsMember));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMember()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMember));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberURIAndFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberURIAndFlagsTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberURIAndFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberURI()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberURITests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberURI));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberAndFlagsAttribute()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
                    [Flags]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberFlagsTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberAndFlagsAttribute));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsEmptyQueryDiagnostics()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "", HasQuerySupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumNullQueryDiagnosticTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsEmptyQueryDiagnostics));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsEmptyQueryWithSupportFlagDiagnostics()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "")]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumNullQueryDiagnosticTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsEmptyQueryWithSupportFlagDiagnostics));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsNullQueryDiagnostics()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = null, HasQuerySupport = true)]
                    public enum TestEnum
                    {
                        Unspecified,
                        ValueOne,
                        ValueTwo
                    }
                }
                """;

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumNullQueryDiagnosticTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsNullQueryDiagnostics));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberEmptyJsonValue()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberEmptyJsonValueTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberEmptyJsonValue));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberEmptyDisplayName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberEmptyDisplayNameTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberEmptyDisplayName));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberNullJsonValue()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberNullJsonValueTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberNullJsonValue));
        }

        [Fact]
        public Task TestGeneratesQueryEnumExtensionsWithCustomEnumMemberNullDisplayName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklEnum(QueryName = "testenum", HasQuerySupport = true)]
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

            return TestHelper.Verify<SimklEnumSourceGenerator>("Enums/QueryEnum",
                "SourceGeneration.QueryEnumMemberNullDisplayNameTests", source,
                customFilename: nameof(TestGeneratesQueryEnumExtensionsWithCustomEnumMemberNullDisplayName));
        }
    }
}
