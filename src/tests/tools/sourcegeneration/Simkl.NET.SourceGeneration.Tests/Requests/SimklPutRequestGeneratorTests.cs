namespace SimklNET.SourceGeneration.Requests
{
    public sealed class SimklPutRequestGeneratorTests
    {
        [Fact]
        public Task TestGeneratePutRequest()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequest",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequest));
        }

        [Fact]
        public Task TestGeneratePutRequestWithExtendedInfo()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes", SupportsExtendedInfo = true)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestExtendedInfo",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithExtendedInfo));
        }

        [Fact]
        public Task TestGeneratePutRequestWithPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes", SupportsPagination = true)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestPagination",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithPagination));
        }

        [Fact]
        public Task TestGeneratePutRequestWithOAuthRequirement()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes", OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestOAuth",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithOAuthRequirement));
        }

        [Fact]
        public Task TestGeneratePutRequestWithAll()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes", SupportsExtendedInfo = true, SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestAll",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithAll));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithNullableParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string?}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestNullableParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithNullableParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterExtendedInfo()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string}", SupportsExtendedInfo = true)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestParameterExtendedInfo",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterExtendedInfo));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string}", SupportsPagination = true)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestParameterPagination",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterPagination));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterOAuthRequirement()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string}", OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestParameterOAuth",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterOAuthRequirement));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterAll()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string}", SupportsExtendedInfo = true, SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestParameterAll",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterAll));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterDefaultTypeString()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id}", SupportsExtendedInfo = true, SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestParameterTypeDefault",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterDefaultTypeString));
        }

        [Fact]
        public Task TestGeneratePutRequestWithMultipleParametersDefaultTypeString()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows/{id}/seasons/{season_number}/episodes/{episode_number}", SupportsExtendedInfo = true, OAuthRequirement = SimklOAuthRequirement.NotRequired)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestMultipleParameterTypeDefault",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithMultipleParametersDefaultTypeString));
        }

        [Fact]
        public Task TestGeneratePutRequestWithMultipleParameters()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows/{id:string}/seasons/{season_number:uint}/episodes/{episode_number:uint}", SupportsExtendedInfo = true, OAuthRequirement = SimklOAuthRequirement.NotRequired)]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestMultipleParameters",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithMultipleParameters));
        }

        [Fact]
        public Task TestGeneratePutRequestWithSlashAtEnd()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows/")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestSlashAtEnd",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithSlashAtEnd));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomEnumParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomEnumParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomOptionalEnumParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomOptionalEnumParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomStringParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal string Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomStringParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomStringParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalStringParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomOptionalStringParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomOptionalStringParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomDateTimeParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestCustomOptionalDateTimeParameter", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestWithCustomOptionalDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomCachedDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter(UseCacheEfficientDateTime = true)]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomCachedDateTimeParameter",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomCachedDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomCachedOptionalDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter(UseCacheEfficientDateTime = true)]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestCustomCachedOptionalDateTimeParameter", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestWithCustomCachedOptionalDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomParametersMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestParameter]
                        internal string Country { get; set; }

                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomParametersMix",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomParametersMix));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomParameterAndExtendedInfoPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows", SupportsExtendedInfo = true, SupportsPagination = true)]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestCustomParameterExtendedPagination", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestWithCustomParameterAndExtendedInfoPagination));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomEnumQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomEnumQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomEnumQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalEnumQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomOptionalEnumQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomOptionalEnumQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomEnumQueryName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("type")]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomEnumQueryName",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomEnumQueryName));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalEnumQueryName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("type")]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomOptionalEnumQueryName",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomOptionalEnumQueryName));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomStringQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("country")]
                        internal string Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomStringQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomStringQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalStringQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("country")]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomOptionalStringQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomOptionalStringQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("start_date")]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomDateTimeQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomOptionalDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("start_date")]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomOptionalDateTimeQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomOptionalDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomCachedDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("start_date", UseCacheEfficientDateTime = true)]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomCachedDateTimeQuery",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomCachedDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomCachedOptionalDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery("start_date", UseCacheEfficientDateTime = true)]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestCustomCachedOptionalDateTimeQuery", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestWithCustomCachedOptionalDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomQueriesMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestQuery("country")]
                        internal string Country { get; set; }

                        [SimklRequestQuery("start_date")]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomQueriesMix",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomQueriesMix));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomQueryAndExtendedInfoPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows", SupportsExtendedInfo = true, SupportsPagination = true)]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomQueryExtendedPagination",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomQueryAndExtendedInfoPagination));
        }

        [Fact]
        public Task TestGeneratePutRequestWithCustomParametersAndQueriesMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestParameter]
                        internal string Country { get; set; }

                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }

                        [SimklRequestQuery]
                        internal SimklListSortOrder? SortOrder { get; set; }

                        [SimklRequestQuery("language")]
                        internal string? Language { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests", "SourceGeneration.PutRequestCustomParametersAndQueriesMix",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithCustomParametersAndQueriesMix));
        }

        [Fact]
        public Task TestGeneratePutRequestParametersQueriesExtendedInfoPagination()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows", SupportsExtendedInfo = true, SupportsPagination = true)]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestParameter]
                        internal string Country { get; set; }

                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }

                        [SimklRequestQuery]
                        internal SimklListSortOrder? SortOrder { get; set; }

                        [SimklRequestQuery("language")]
                        internal string? Language { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestCustomParametersAndQueriesMixExtendedInfoPagination", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestParametersQueriesExtendedInfoPagination));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterAndQueryAttributeDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestParameter]
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterQueryAttributeDiagnostic", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestWithParameterAndQueryAttributeDiagnostic));
        }

        [Fact]
        public Task TestGeneratePutRequestQueryAttributeNameRequiredDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("shows")]
                    public sealed partial class TestPutRequest
                    {
                        [SimklRequestQuery]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestQueryAttributeNameRequiredDiagnostic", source, RequestTestType.PutRequest,
                nameof(TestGeneratePutRequestQueryAttributeNameRequiredDiagnostic));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterRequiredDefaultStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterRequiredDefaultStringVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterRequiredDefaultStringVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterRequiredStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterRequiredStringVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterRequiredStringVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterOptionalDefaultStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id?!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterOptionalDefaultStringVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterOptionalDefaultStringVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterOptionalStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:string?!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterOptionalStringVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterOptionalStringVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterRequiredIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:int!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterRequiredIntVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterRequiredIntVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterOptionalIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:int?!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterOptionalIntVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterOptionalIntVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterRequiredUIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:uint!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterRequiredUIntVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterRequiredUIntVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterOptionalUIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id:uint?!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterOptionalUIntVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterOptionalUIntVerification));
        }

        [Fact]
        public Task TestGeneratePutRequestWithParameterMixedVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPutRequest("notes/{id1:string!!}/{id2:string?!!}/{id3!!}/{id4?!!}/{nr1:int!!}/{nr2:uint!!}/{nr3:int?!!}/{nr4:uint?!!}")]
                    public sealed partial class TestPutRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPutRequestSourceGenerator>("Requests",
                "SourceGeneration.PutRequestParameterMixedVerification",
                source, RequestTestType.PutRequest, nameof(TestGeneratePutRequestWithParameterMixedVerification));
        }
    }
}
