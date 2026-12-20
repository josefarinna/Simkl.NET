namespace SimklNET.SourceGeneration.Requests
{
    public sealed class SimklPostRequestGeneratorTests
    {
        [Fact]
        public Task TestGeneratePostRequest()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequest",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequest));
        }

        [Fact]
        public Task TestGeneratePostRequestWithPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes", SupportsPagination = true)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestPagination",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithPagination));
        }

        [Fact]
        public Task TestGeneratePostRequestWithOAuthRequirement()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes", OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestOAuth",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithOAuthRequirement));
        }

        [Fact]
        public Task TestGeneratePostRequestWithAll()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes", SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestAll",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithAll));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestParameter",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithNullableParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string?}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestNullableParameter",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithNullableParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string}", SupportsPagination = true)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestParameterPagination",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterPagination));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterOAuthRequirement()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string}", OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestParameterOAuth",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterOAuthRequirement));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterAll()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string}", SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestParameterAll",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterAll));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterDefaultTypeString()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id}", SupportsPagination = true, OAuthRequirement = SimklOAuthRequirement.Required)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestParameterTypeDefault",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterDefaultTypeString));
        }

        [Fact]
        public Task TestGeneratePostRequestWithMultipleParametersDefaultTypeString()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows/{id}/seasons/{season_number}/episodes/{episode_number}", OAuthRequirement = SimklOAuthRequirement.NotRequired)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestMultipleParameterTypeDefault", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithMultipleParametersDefaultTypeString));
        }

        [Fact]
        public Task TestGeneratePostRequestWithMultipleParameters()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows/{id:string}/seasons/{season_number:uint}/episodes/{episode_number:uint}", OAuthRequirement = SimklOAuthRequirement.NotRequired)]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestMultipleParameters",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithMultipleParameters));
        }

        [Fact]
        public Task TestGeneratePostRequestWithSlashAtEnd()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows/")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestSlashAtEnd",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithSlashAtEnd));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomEnumParameter",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomEnumParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalEnumParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomOptionalEnumParameter",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomOptionalEnumParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomStringParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal required string Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomStringParameter",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomStringParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalStringParameter()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomOptionalStringParameter", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomOptionalStringParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomDateTimeParameter",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomOptionalDateTimeParameter", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomOptionalDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomCachedDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter(UseCacheEfficientDateTime = true)]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomCachedDateTimeParameter", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomCachedDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomCachedOptionalDateTimeParameter()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter(UseCacheEfficientDateTime = true)]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomCachedOptionalDateTimeParameter", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomCachedOptionalDateTimeParameter));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomParametersMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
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

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomParametersMix",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomParametersMix));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomParameterAndPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows", SupportsPagination = true)]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomParameterExtendedPagination", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomParameterAndPagination));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomEnumQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomEnumQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomEnumQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalEnumQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomOptionalEnumQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomOptionalEnumQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomEnumQueryName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("type")]
                        internal SimklListType ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomEnumQueryName",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomEnumQueryName));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalEnumQueryName()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("type")]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomOptionalEnumQueryName",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomOptionalEnumQueryName));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomStringQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("country")]
                        internal required string Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomStringQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomStringQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalStringQuery()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("country")]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomOptionalStringQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomOptionalStringQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("start_date")]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomDateTimeQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomOptionalDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("start_date")]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomOptionalDateTimeQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomOptionalDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomCachedDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("start_date", UseCacheEfficientDateTime = true)]
                        internal DateTime StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomCachedDateTimeQuery",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomCachedDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomCachedOptionalDateTimeQuery()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery("start_date", UseCacheEfficientDateTime = true)]
                        internal DateTime? StartDate { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomCachedOptionalDateTimeQuery", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomCachedOptionalDateTimeQuery));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomQueriesMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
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

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestCustomQueriesMix",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithCustomQueriesMix));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomQueryAndPagination()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows", SupportsPagination = true)]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomQueryExtendedPagination", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomQueryAndPagination));
        }

        [Fact]
        public Task TestGeneratePostRequestWithCustomParametersAndQueriesMix()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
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

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomParametersAndQueriesMix", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithCustomParametersAndQueriesMix));
        }

        [Fact]
        public Task TestGeneratePostRequestParametersQueriesPagination()
        {
            string source = """
                using System;
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows", SupportsPagination = true)]
                    public sealed partial class TestPostRequest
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

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestCustomParametersAndQueriesMixPagination", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestParametersQueriesPagination));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterAndQueryAttributeDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        [SimklRequestQuery]
                        internal SimklListType? ListType { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterQueryAttributeDiagnostic", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestWithParameterAndQueryAttributeDiagnostic));
        }

        [Fact]
        public Task TestGeneratePostRequestQueryAttributeNameRequiredDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("shows")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestQuery]
                        internal string? Country { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestQueryAttributeNameRequiredDiagnostic", source, RequestTestType.PostRequest,
                nameof(TestGeneratePostRequestQueryAttributeNameRequiredDiagnostic));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterRequiredDefaultStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterRequiredDefaultStringVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterRequiredDefaultStringVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterRequiredStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterRequiredStringVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterRequiredStringVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterOptionalDefaultStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id?!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterOptionalDefaultStringVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterOptionalDefaultStringVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterOptionalStringVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:string?!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterOptionalStringVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterOptionalStringVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterRequiredIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:int!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterRequiredIntVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterRequiredIntVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterOptionalIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:int?!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterOptionalIntVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterOptionalIntVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterRequiredUIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:uint!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterRequiredUIntVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterRequiredUIntVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterOptionalUIntVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:uint?!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterOptionalUIntVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterOptionalUIntVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithParameterMixedVerification()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id1:string!!}/{id2:string?!!}/{id3!!}/{id4?!!}/{nr1:int!!}/{nr2:uint!!}/{nr3:int?!!}/{nr4:uint?!!}")]
                    public sealed partial class TestPostRequest
                    {
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests",
                "SourceGeneration.PostRequestParameterMixedVerification",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithParameterMixedVerification));
        }

        [Fact]
        public Task TestGeneratePostRequestWithPayload()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public string? Payload { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestWithPayload",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithPayload));
        }

        [Fact]
        public Task TestGeneratePostRequestWithRequiredPayload()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public required string Payload { get; init; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestWithRequiredPayload",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithRequiredPayload));
        }

        [Fact]
        public Task TestGeneratePostRequestWithPayloadValidate()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public required SimklNotePost Payload { get; init; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestWithPayloadValidate",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithPayloadValidate));
        }

        [Fact]
        public Task TestGeneratePostRequestWithListPayload()
        {
            // The content is serialized with the declared interface type, which the serializer context registers, not with the runtime type.
            string source = """
                using System.Collections.Generic;
                using SimklNET;

                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public required IList<SimklNotePost> Payload { get; init; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestWithListPayload",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithListPayload));
        }

        [Fact]
        public Task TestGeneratePostRequestWithOptionalPayloadValidate()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public SimklNotePost? Payload { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestWithOptionalPayloadValidate",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithOptionalPayloadValidate));
        }

        [Fact]
        public Task TestGeneratePostRequestWithPayloadAlreadyDeclaredDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public string? Payload { get; set; }

                        [SimklRequestPayload]
                        public string? OtherPayload { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestPayloadAlreadyDeclaredDiagnostic",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithPayloadAlreadyDeclaredDiagnostic));
        }

        [Fact]
        public Task TestGeneratePostRequestWithPayloadConflictDiagnostic()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestParameter]
                        [SimklRequestPayload]
                        public string? Payload { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestPayloadConflictDiagnostic",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithPayloadConflictDiagnostic));
        }

        [Fact]
        public Task TestGeneratePostRequestWithOptionalPayloadWithoutValidateMethod()
        {
            string source = """
                using SimklNET;
                
                namespace SourceGeneraterTestNamespace
                {
                    [SimklPostRequest("notes/{id:uint!!}")]
                    public sealed partial class TestPostRequest
                    {
                        [SimklRequestPayload]
                        public string? Payload { get; set; }
                    }
                }
                """;

            return TestHelper.Verify<SimklPostRequestSourceGenerator>("Requests", "SourceGeneration.PostRequestOptionalPayloadWithoutValidateMethod",
                source, RequestTestType.PostRequest, nameof(TestGeneratePostRequestWithOptionalPayloadWithoutValidateMethod));
        }
    }
}
