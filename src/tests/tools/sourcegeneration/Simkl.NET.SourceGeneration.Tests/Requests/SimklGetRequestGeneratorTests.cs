namespace SimklNET.SourceGeneration.Requests
{
    public sealed class SimklGetRequestGeneratorTests
    {
        [Fact]
        public Task TestGenerateGetRequest()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequest",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequest));
        }

        [Fact]
        public Task TestGenerateGetRequestWithPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes", SupportsPagination = true)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestPagination",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithPagination));
        }

        [Fact]
        public Task TestGenerateGetRequestWithOAuthRequirement()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes", OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestOAuth",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithOAuthRequirement));
        }

        [Fact]
        public Task TestGenerateGetRequestWithAll()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes", SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestAll",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithAll));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithNullableParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string?}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestNullableParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithNullableParameter));
        }

        // Omitted optional placeholders, next to each other or at the end, leave no empty segments in the path.
        [Fact]
        public Task TestGenerateGetRequestWithConsecutiveAndTrailingOptionalParameters()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{first?}/{second?}/items/{last?}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestConsecutiveOptionalParameters",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithConsecutiveAndTrailingOptionalParameters));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string}", SupportsPagination = true)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestParameterPagination",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterPagination));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterOAuthRequirement()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string}", OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestParameterOAuth",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterOAuthRequirement));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterAll()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string}", SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestParameterAll",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterAll));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterDefaultTypeString()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id}", SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestParameterTypeDefault",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterDefaultTypeString));
        }

        [Fact]
        public Task TestGenerateGetRequestWithMultipleParametersDefaultTypeString()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows/{id}/seasons/{season_number}/episodes/{episode_number}", OAuthRequirement = SimklOAuthRequirement.NotRequired)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestMultipleParameterTypeDefault",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithMultipleParametersDefaultTypeString));
        }

        [Fact]
        public Task TestGenerateGetRequestWithEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("comments/{type:SimklReactionType!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestEnumParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithEnumParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithMultipleParameters()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows/{id:string}/seasons/{season_number:uint}/episodes/{episode_number:uint}", OAuthRequirement = SimklOAuthRequirement.NotRequired)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestMultipleParameters",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithMultipleParameters));
        }

        [Fact]
        public Task TestGenerateGetRequestWithSlashAtEnd()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows/")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestSlashAtEnd",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithSlashAtEnd));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomEnumParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomEnumParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomOptionalEnumParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomOptionalEnumParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomStringParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal required string Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomStringParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomStringParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalStringParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomOptionalStringParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomOptionalStringParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomDateTimeParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomDateTimeParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestCustomOptionalDateTimeParameter", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestWithCustomOptionalDateTimeParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomCachedDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter(UseCacheEfficientDateTime = true)]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomCachedDateTimeParameter",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomCachedDateTimeParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomCachedOptionalDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter(UseCacheEfficientDateTime = true)]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestCustomCachedOptionalDateTimeParameter", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestWithCustomCachedOptionalDateTimeParameter));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomParametersMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestParameter]
                        internal required string Country { get; set; }

                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomParametersMix",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomParametersMix));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomParameterAndPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows", SupportsPagination = true)]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestCustomParameterExtendedPagination", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestWithCustomParameterAndPagination));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomEnumQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomEnumQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomEnumQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalEnumQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomOptionalEnumQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomOptionalEnumQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomEnumQueryName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("type")]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomEnumQueryName",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomEnumQueryName));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalEnumQueryName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("type")]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomOptionalEnumQueryName",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomOptionalEnumQueryName));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomStringQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("country")]
                        internal required string Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomStringQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomStringQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalStringQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("country")]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomOptionalStringQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomOptionalStringQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("start_date")]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomDateTimeQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomDateTimeQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomOptionalDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("start_date")]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomOptionalDateTimeQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomOptionalDateTimeQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomCachedDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("start_date", UseCacheEfficientDateTime = true)]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomCachedDateTimeQuery",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomCachedDateTimeQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomCachedOptionalDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("start_date", UseCacheEfficientDateTime = true)]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestCustomCachedOptionalDateTimeQuery", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestWithCustomCachedOptionalDateTimeQuery));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomQueriesMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestQuery("country")]
                        internal required string Country { get; set; }

                        [SimklRequestQuery("start_date")]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomQueriesMix",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomQueriesMix));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomQueryAndPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows", SupportsPagination = true)]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomQueryExtendedPagination",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomQueryAndPagination));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomParametersAndQueriesMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestParameter]
                        internal required string Country { get; set; }

                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }

                        [SimklRequestQuery]
                        internal SimklListSortOrder? SortOrder { get; set; }

                        [SimklRequestQuery("language")]
                        internal string? Language { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomParametersAndQueriesMix",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomParametersAndQueriesMix));
        }

        [Fact]
        public Task TestGenerateGetRequestParametersQueriesPagination()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows", SupportsPagination = true)]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                
                        [SimklRequestParameter]
                        internal required string Country { get; set; }

                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }

                        [SimklRequestQuery]
                        internal SimklListSortOrder? SortOrder { get; set; }

                        [SimklRequestQuery("language")]
                        internal string? Language { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestCustomParametersAndQueriesMixPagination", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestParametersQueriesPagination));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterAndQueryAttributeDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterQueryAttributeDiagnostic", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestWithParameterAndQueryAttributeDiagnostic));
        }

        [Fact]
        public Task TestGenerateGetRequestQueryAttributeNameRequiredDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestQueryAttributeNameRequiredDiagnostic", source, RequestTestType.GetRequest,
                nameof(TestGenerateGetRequestQueryAttributeNameRequiredDiagnostic));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterRequiredDefaultStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterRequiredDefaultStringVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterRequiredDefaultStringVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterRequiredStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterRequiredStringVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterRequiredStringVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterOptionalDefaultStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id?!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterOptionalDefaultStringVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterOptionalDefaultStringVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterOptionalStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:string?!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterOptionalStringVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterOptionalStringVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterRequiredIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:int!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterRequiredIntVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterRequiredIntVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterOptionalIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:int?!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterOptionalIntVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterOptionalIntVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterRequiredUIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:uint!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterRequiredUIntVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterRequiredUIntVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterOptionalUIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id:uint?!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterOptionalUIntVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterOptionalUIntVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithParameterMixedVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("notes/{id1:string!!}/{id2:string?!!}/{id3!!}/{id4?!!}/{nr1:int!!}/{nr2:uint!!}/{nr3:int?!!}/{nr4:uint?!!}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests",
                "SourceGeneration.GetRequestParameterMixedVerification",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithParameterMixedVerification));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomBooleanParameters()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal bool Extended { get; set; }

                        [SimklRequestParameter]
                        internal bool? Specials { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomBooleanParameters",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomBooleanParameters));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomBooleanQueries()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("extended")]
                        internal bool Extended { get; set; }

                        [SimklRequestQuery("specials")]
                        internal bool? Specials { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomBooleanQueries",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomBooleanQueries));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomObjectQueries()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("filter")]
                        internal SimklNotePost Filter { get; set; } = new();

                        [SimklRequestQuery("optional_filter")]
                        internal SimklNotePost? OptionalFilter { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomObjectQueries",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomObjectQueries));
        }

        [Fact]
        public Task TestGenerateGetRequestWithUnsupportedPropertyTypes()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal double Score { get; set; }

                        [SimklRequestParameter]
                        internal int[]? IDs { get; set; }

                        [SimklRequestQuery("score")]
                        internal double QueryScore { get; set; }

                        [System.Obsolete]
                        internal string? Other { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestUnsupportedPropertyTypes",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithUnsupportedPropertyTypes));
        }

        [Fact]
        public Task TestGenerateGetRequestWithEnumPlaceHolders()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("lists/{type:SimklListType?!!}/{sort:SimklListSortOrder?}/{date:DateTime}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestEnumPlaceHolders",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithEnumPlaceHolders));
        }

        [Fact]
        public Task TestGenerateGetRequestWithEmptyUriPathDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestEmptyUriPathDiagnostic",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithEmptyUriPathDiagnostic));
        }

        [Fact]
        public Task TestGenerateGetRequestWithCustomIntegerParameters()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestParameter]
                        internal uint Season { get; set; }

                        [SimklRequestParameter]
                        internal uint? Episode { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomIntegerParameters",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomIntegerParameters));
        }

        // Placeholder names are converted to PascalCase (also uppercase letters and digits), optional placeholders are nullable,
        // and integers, dates and booleans are formatted independently of the culture.
        [Fact]
        public Task TestGenerateGetRequestWithPlaceHolderNamesAndTypes()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("users/{ID}/lists/{list_2}/items/{item?:uint}/{name?}/{date:DateTime}/{flag:bool}/{count:int}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestPlaceHolderNamesAndTypes",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithPlaceHolderNamesAndTypes));
        }

        // The markers '?' and "!!" can follow the name of a placeholder with a type, and don't apply to the next placeholder.
        [Fact]
        public Task TestGenerateGetRequestWithMarkersAfterPlaceHolderName()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("lists/{list_id?:uint}/{name}/{season!!:uint}/{episode}")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestMarkersAfterPlaceHolderName",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithMarkersAfterPlaceHolderName));
        }

        // Without the syntax of the attribute (it is only in a referenced assembly), the HTTP method is known from its type.
        // Other attributes of the class are ignored, as is a property of a Simkl enum without members.
        [Fact]
        public Task TestGenerateGetRequestWithAttributeOfReferencedAssembly()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [System.Obsolete]
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("empty")]
                        internal SimklEmptyType? Empty { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests/Get", "SourceGeneration.GetRequestAttributeOfReferencedAssembly",
                source, customFilename: nameof(TestGenerateGetRequestWithAttributeOfReferencedAssembly));
        }

        // An argument, which is set twice, is an error of the compiler, but the generator doesn't throw.
        [Fact]
        public Task TestGenerateGetRequestWithDuplicateNamedArgument()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows", SupportsPagination = true, SupportsPagination = false)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestDuplicateNamedArgument",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithDuplicateNamedArgument));
        }

        // An attribute without the path is an error of the compiler, which the generator reports as an invalid path.
        [Fact]
        public Task TestGenerateGetRequestWithoutUriPathDiagnostic()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestWithoutUriPathDiagnostic",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithoutUriPathDiagnostic));
        }

        // A required integer is always sent, an optional one only if it is not 0.
        [Fact]
        public Task TestGenerateGetRequestWithCustomIntegerQueries()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery("season")]
                        internal uint Season { get; set; }

                        [SimklRequestQuery("episode")]
                        internal uint? Episode { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestCustomIntegerQueries",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithCustomIntegerQueries));
        }

        // A value, which is not a member of the enum, has no name, so the request has no OAuth requirement.
        [Fact]
        public Task TestGenerateGetRequestWithUndefinedOAuthRequirement()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows", OAuthRequirement = (SimklOAuthRequirement)99)]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestUndefinedOAuthRequirement",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithUndefinedOAuthRequirement));
        }

        // A value of another type is an error of the compiler, and the request has no OAuth requirement.
        [Fact]
        public Task TestGenerateGetRequestWithInvalidOAuthRequirement()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows", OAuthRequirement = "Required")]
                    public sealed partial class TestGetRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestInvalidOAuthRequirement",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithInvalidOAuthRequirement));
        }

        // Arguments without a matching constructor are an error of the compiler, and the query has no name.
        [Fact]
        public Task TestGenerateGetRequestWithInvalidQueryArgumentsDiagnostic()
        {
            string source = """
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklGetRequest("shows")]
                    public sealed partial class TestGetRequest
                    {
                        [SimklRequestQuery(1, 2)]
                        internal string? Query { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklGetRequestSourceGenerator>("Requests", "SourceGeneration.GetRequestInvalidQueryArgumentsDiagnostic",
                source, RequestTestType.GetRequest, nameof(TestGenerateGetRequestWithInvalidQueryArgumentsDiagnostic));
        }
    }
}
