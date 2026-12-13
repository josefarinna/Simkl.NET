using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Common
{
    internal static class DiagnosticDescriptors
    {
        private const string EnumsCategory = "Simkl.NET.SourceGeneration.Enums";
        private const string RequestsCategory = "Simkl.NET.SourceGeneration.Requests";

        public static DiagnosticDescriptor InvalidQueryNameValue { get; } = new(
            id: "SIMKLNET1001",
            title: "Invalid query name value for Simkl enum.",
            messageFormat: "Query name value for Simkl enum is null or empty.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor InvalidDisplayNameValue { get; } = new(
            id: "SIMKLNET1002",
            title: "Invalid display name value for Simkl enum member.",
            messageFormat: "Display name for Simkl enum member is null or not of type 'string'.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor InvalidJsonValue { get; } = new(
            id: "SIMKLNET1003",
            title: "Invalid json value for Simkl enum member.",
            messageFormat: "Json value for Simkl enum member is null or not of type 'string'.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor InvalidUriValue { get; } = new(
            id: "SIMKLNET1004",
            title: "Invalid URI value for Simkl enum member.",
            messageFormat: "URI value for Simkl enum member is null or not of type 'string'.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor InvalidQuerySupportAndQueryNameCombination { get; } = new(
            id: "SIMKLNET1005",
            title: "Invalid query support and query name combination",
            messageFormat: "Query support is enabled but query name is null or empty.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor NoCustomValuesProvidedForEnumMemberAttribute { get; } = new(
            id: "SIMKLNET1006",
            title: "Empty Simkl enum member attribute declared",
            messageFormat: "Simkl enum member attribute declared without any custom values.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor InvalidRequestUriPathValue { get; } = new(
            id: "SIMKLNET1007",
            title: "Invalid URI path for Simkl request",
            messageFormat: "URI path for Simkl request is null, empty or not of type 'string'.",
            category: RequestsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor RequestAndQueryBothDeclared { get; } = new(
            id: "SIMKLNET1008",
            title: "Property has both request and query attribute",
            messageFormat: "SimklRequestParameterAttribute and SimklRequestQueryAttribute are both declared. Only one of them is allowed.",
            category: RequestsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor QueryNameIsRequired { get; } = new(
            id: "SIMKLNET1009",
            title: "Property type is not a Simkl enum type and needs a query name.",
            messageFormat: "SimklRequestQueryAttribute specified without a query name on a property type which is not a Simkl enum.",
            category: RequestsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor InvalidCustomJsonSeparator { get; } = new(
            id: "SIMKLNET1010",
            title: "Invalid JSON separator value for Simkl enum.",
            messageFormat: "JSON separator value for Simkl enum is null or empty.",
            category: EnumsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor RequestPayloadAlreadyDeclared { get; } = new(
            id: "SIMKLNET1011",
            title: "Multiple request payloads declared",
            messageFormat: "SimklRequestPayloadAttribute is declared more than once. Only one is allowed.",
            category: RequestsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor RequestPayloadConflict { get; } = new(
            id: "SIMKLNET1012",
            title: "Property has payload and parameter or query attribute",
            messageFormat: "SimklRequestPayloadAttribute cannot be declared with SimklRequestParameterAttribute or SimklRequestQueryAttribute. Only one of them is allowed.",
            category: RequestsCategory,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);
    }
}
