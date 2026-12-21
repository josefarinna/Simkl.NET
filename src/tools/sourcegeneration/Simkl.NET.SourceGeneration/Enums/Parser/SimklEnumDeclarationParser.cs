using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using SimklNET.SourceGeneration.Common;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Enums
{
    internal sealed class SimklEnumDeclarationParser
    {
        private readonly KnownEnumSymbols _knownEnumSymbols;
        private INamedTypeSymbol? _enumDeclarationSymbol;
        private bool _hasFlagsAttribute;
        private string _queryName = string.Empty;
        private bool _hasPathSupport;
        private bool _hasQuerySupport;
        private bool _supportNumberDeserialization;
        private readonly List<EnumMemberGenerationSpecification> _enumMembers = [];
        private string _customJsonSeparator = "_";

        public List<DiagnosticInfo> Diagnostics { get; } = [];

        public SimklEnumDeclarationParser(KnownEnumSymbols knownEnumSymbols)
        {
            _knownEnumSymbols = knownEnumSymbols;
        }

        public EnumGenerationSpecification? ParseSimklEnumDeclaration(EnumDeclarationSyntax enumDeclaration,
            SemanticModel semanticModel, CancellationToken cancellationToken)
        {
            // The generator only parses enums with the SimklEnum attribute, so the compilation contains the attribute type.
            cancellationToken.ThrowIfCancellationRequested();

            GetEnumSymbol(enumDeclaration, semanticModel, cancellationToken);

            if (!ParseEnumAttributes(_enumDeclarationSymbol!, cancellationToken))
            {
                return null;
            }

            if (!ParseEnumMembers(_enumDeclarationSymbol!, cancellationToken))
            {
                return null;
            }

            return new EnumGenerationSpecification
            {
                Name = _enumDeclarationSymbol!.Name,
                Namespace = _enumDeclarationSymbol.ContainingNamespace.ToDisplayString(),
                HasFlagsAttribute = _hasFlagsAttribute,
                QueryName = _queryName,
                HasPathSupport = _hasPathSupport,
                HasQuerySupport = _hasQuerySupport,
                SupportNumberDeserialization = _supportNumberDeserialization,
                Members = _enumMembers.ToImmutableEquatableArray()
            };
        }

        private void GetEnumSymbol(EnumDeclarationSyntax enumDeclaration, SemanticModel semanticModel, CancellationToken cancellationToken)
        {
            _enumDeclarationSymbol = (INamedTypeSymbol?)semanticModel.GetDeclaredSymbol(enumDeclaration, cancellationToken);
            Debug.Assert(_enumDeclarationSymbol != null);
        }

        private bool ParseEnumAttributes(INamedTypeSymbol enumTypeSymbol, CancellationToken cancellationToken)
        {
            AttributeData? simklEnumAttribute = null;

            foreach (AttributeData attributeData in enumTypeSymbol.GetAttributes())
            {
                cancellationToken.ThrowIfCancellationRequested();

                INamedTypeSymbol? attributeClass = attributeData.AttributeClass;

                if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownEnumSymbols.SystemFlagsAttributeType))
                    _hasFlagsAttribute = true;
                else if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownEnumSymbols.SimklEnumAttributeType))
                {
                    simklEnumAttribute = attributeData;

                    if (!ParseSimklEnumAttribute(attributeData))
                        return false;
                }
            }

            if (_hasQuerySupport && string.IsNullOrWhiteSpace(_queryName))
            {
                // The generator only parses enums with the SimklEnum attribute, so it was found.
                ReportDiagnostic(DiagnosticDescriptors.InvalidQuerySupportAndQueryNameCombination, simklEnumAttribute!);
                return false;
            }

            return true;
        }

        private bool ParseSimklEnumAttribute(AttributeData attributeData)
        {
            ImmutableDictionary<string, TypedConstant> namedArguments = ToNamedArgumentsDictionary(attributeData);

            if (namedArguments.TryGetValue(EnumConstants.SimklEnumPropertyJsonSeparator, out TypedConstant jsonSeparatorConstant)
                && jsonSeparatorConstant.Value is string jsonSeparator)
            {
                if (string.IsNullOrEmpty(jsonSeparator))
                {
                    ReportDiagnostic(DiagnosticDescriptors.InvalidCustomJsonSeparator, attributeData);
                    return false;
                }

                _customJsonSeparator = jsonSeparator;
            }

            if (namedArguments.TryGetValue(EnumConstants.SimklEnumPropertyQueryName, out TypedConstant queryNameConstant)
                && queryNameConstant.Value is string queryName)
            {
                if (string.IsNullOrEmpty(queryName))
                {
                    ReportDiagnostic(DiagnosticDescriptors.InvalidQueryNameValue, attributeData);
                    return false;
                }

                _queryName = queryName;
            }

            if (namedArguments.TryGetValue(EnumConstants.SimklEnumPropertyHasPathSupport, out TypedConstant hasPathSupportConstant)
                && hasPathSupportConstant.Value is bool hasPathSupport)
            {
                _hasPathSupport = hasPathSupport;
            }

            if (namedArguments.TryGetValue(EnumConstants.SimklEnumPropertyHasQuerySupport, out TypedConstant hasQuerySupportConstant)
                && hasQuerySupportConstant.Value is bool hasQuerySupport)
            {
                _hasQuerySupport = hasQuerySupport;
            }

            if (namedArguments.TryGetValue(EnumConstants.SimklEnumPropertySupportNumberDeserialization, out TypedConstant supportNumberDeserializationConstant)
                && supportNumberDeserializationConstant.Value is bool supportNumberDeserialization)
            {
                _supportNumberDeserialization = supportNumberDeserialization;
            }

            return true;
        }

        private bool ParseEnumMembers(INamedTypeSymbol enumTypeSymbol, CancellationToken cancellationToken)
        {
            foreach (ISymbol enumMember in enumTypeSymbol.GetMembers())
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (enumMember is not IFieldSymbol enumField || enumField.ConstantValue == null)
                    continue;

                if (!TryParseEnumMember(enumField, cancellationToken, out EnumMemberGenerationSpecification? memberSpecification))
                    return false;

                _enumMembers.Add(memberSpecification!);
            }

            return true;
        }

        private bool TryParseEnumMember(IFieldSymbol enumField, CancellationToken cancellationToken, out EnumMemberGenerationSpecification? memberSpecification)
        {
            memberSpecification = null;

            string enumMemberName = enumField.Name;
            string displayName = enumMemberName.ToDisplayName();
            string jsonValue = enumMemberName.ToLowercaseNamingConvention(_customJsonSeparator);
            string? customUriValue = null;
            bool hasSimklEnumMemberAttribute = false;

            foreach (AttributeData attributeData in enumField.GetAttributes())
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!SymbolEqualityComparer.Default.Equals(attributeData.AttributeClass, _knownEnumSymbols.SimklEnumMemberAttributeType))
                    continue;

                hasSimklEnumMemberAttribute = true;

                if (!TryParseEnumMemberAttribute(attributeData, out string? customJsonValue, out string? attributeUriValue, out string? customDisplayName))
                    return false;

                jsonValue = customJsonValue ?? jsonValue;
                customUriValue = attributeUriValue ?? customUriValue;
                displayName = customDisplayName ?? displayName;
            }

            memberSpecification = new EnumMemberGenerationSpecification
            {
                Name = enumMemberName,
                NumericValue = GetNumericValue(enumField.ConstantValue),
                IsSingleBit = IsSingleBit(enumField.ConstantValue),
                HasSimklEnumMemberAttribute = hasSimklEnumMemberAttribute,
                JsonValue = jsonValue,
                // Without a custom URI value, the URI value is the same as the (possibly custom) JSON value.
                UriValue = customUriValue ?? jsonValue,
                DisplayName = displayName
            };

            return true;
        }

        /// <summary>
        /// Gets the value of an enum member as a literal of <see langword="long" />, or <see langword="null" />, if it doesn't fit
        /// (a <see langword="ulong" /> value above <see cref="long.MaxValue" />).
        /// </summary>
        private static string? GetNumericValue(object? constantValue)
            => constantValue is ulong value && value > long.MaxValue
                ? null
                : Convert.ToInt64(constantValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

        /// <summary>
        /// Whether the value of an enum member is a single bit. A negative value (the highest bit of a signed type) has the bits of a
        /// <see langword="long" />, so it is not.
        /// </summary>
        private static bool IsSingleBit(object? constantValue)
        {
            ulong bits = constantValue is ulong value ? value : unchecked((ulong)Convert.ToInt64(constantValue, CultureInfo.InvariantCulture));
            return bits != 0 && (bits & (bits - 1)) == 0;
        }

        private bool TryParseEnumMemberAttribute(AttributeData attributeData, out string? jsonValue, out string? uriValue, out string? displayName)
        {
            ImmutableDictionary<string, TypedConstant> namedArguments = ToNamedArgumentsDictionary(attributeData);

            uriValue = null;
            displayName = null;

            if (!TryGetOptionalStringArgument(attributeData, namedArguments, EnumConstants.SimklEnumMemberPropertyJsonValue, DiagnosticDescriptors.InvalidJsonValue, out jsonValue)
                || !TryGetOptionalStringArgument(attributeData, namedArguments, EnumConstants.SimklEnumMemberPropertyUriValue, DiagnosticDescriptors.InvalidUriValue, out uriValue)
                || !TryGetOptionalStringArgument(attributeData, namedArguments, EnumConstants.SimklEnumMemberPropertyDisplayName, DiagnosticDescriptors.InvalidDisplayNameValue, out displayName))
            {
                return false;
            }

            if (jsonValue == null && uriValue == null && displayName == null)
                ReportDiagnostic(DiagnosticDescriptors.NoCustomValuesProvidedForEnumMemberAttribute, attributeData);

            return true;
        }

        /// <summary>
        /// Gets the string value of an optional named attribute argument.
        /// Returns <see langword="false" /> and reports the given diagnostic, if the argument is set, but is not a string.
        /// </summary>
        private bool TryGetOptionalStringArgument(AttributeData attributeData, ImmutableDictionary<string, TypedConstant> namedArguments, string argumentName,
            DiagnosticDescriptor invalidValueDescriptor, out string? value)
        {
            value = null;

            if (!namedArguments.TryGetValue(argumentName, out TypedConstant constant))
                return true;

            if (constant.Value is not string stringValue)
            {
                ReportDiagnostic(invalidValueDescriptor, attributeData);
                return false;
            }

            value = stringValue;
            return true;
        }

        /// <summary>
        /// Gets the named arguments of an attribute. An argument, which is set twice in invalid code (the compiler reports it, while
        /// the generator still runs), has its first value, instead of throwing.
        /// </summary>
        private static ImmutableDictionary<string, TypedConstant> ToNamedArgumentsDictionary(AttributeData attributeData)
            => attributeData.NamedArguments
                .GroupBy(namedArgument => namedArgument.Key, StringComparer.Ordinal)
                .ToImmutableDictionary(group => group.Key, group => group.First().Value, StringComparer.Ordinal);

        /// <summary>
        /// Reports a diagnostic at the attribute, which causes it (of the enum or of a member). The enum is declared in source, so its
        /// attributes and those of its members have syntax.
        /// </summary>
        private void ReportDiagnostic(DiagnosticDescriptor descriptor, AttributeData attributeData)
            => Diagnostics.Add(DiagnosticInfo.Create(descriptor, attributeData.ApplicationSyntaxReference!.GetSyntax().GetLocation()));
    }
}
