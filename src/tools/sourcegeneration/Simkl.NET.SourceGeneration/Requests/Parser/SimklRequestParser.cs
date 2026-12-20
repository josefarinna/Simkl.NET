using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Diagnostics;
using SimklNET.SourceGeneration.Common;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Requests
{
    internal sealed class SimklRequestParser
    {
        private readonly KnownRequestSymbols _knownRequestSymbols;
        private INamedTypeSymbol? _requestClassDeclarationSymbol;
        private Location? _requestClassDeclarationLocation;

        private string _httpMethodValue = string.Empty;
        private string _uriPath = string.Empty;
        private bool _requestSupportsPagination;
        private bool _requestHasOAuthRequirementDefined;
        private string _requestOAuthRequirementValue = string.Empty;
        private readonly List<RequestParameterGenerationSpecification> _requestParameters = [];
        private readonly List<RequestQueryGenerationSpecification> _requestQueries = [];
        private RequestPayloadGenerationSpecification? _requestPayload;

        internal List<DiagnosticInfo> Diagnostics { get; } = [];

        internal SimklRequestParser(KnownRequestSymbols knownRequestSymbols)
        {
            _knownRequestSymbols = knownRequestSymbols;

        }

        internal RequestGenerationSpecification? Parse(ClassDeclarationSyntax classDeclaration, SemanticModel semanticModel, CancellationToken cancellationToken)
        {
            // The generator only parses classes with a request attribute, so the compilation contains the request attribute types.
            cancellationToken.ThrowIfCancellationRequested();
            GetClassSymbolAndLocation(classDeclaration, semanticModel, cancellationToken);

            if (!ParseAttributes(cancellationToken))
            {
                return null;
            }

            if (!ParseProperties(cancellationToken))
            {
                return null;
            }

            return CreateSpecification();
        }

        private bool ParseAttributes(CancellationToken cancellationToken)
        {
            Debug.Assert(_requestClassDeclarationSymbol != null);

            foreach (AttributeData attributeData in _requestClassDeclarationSymbol!.GetAttributes())
            {
                cancellationToken.ThrowIfCancellationRequested();

                string? httpMethod = GetHttpMethod(attributeData.AttributeClass);

                if (httpMethod != null)
                {
                    // The attribute, where it is applied to the request class, not its declaration. The class is declared in the
                    // source, so its attributes have their syntax.
                    Location attributeLocation = attributeData.ApplicationSyntaxReference!.GetSyntax(cancellationToken).GetLocation();
                    _httpMethodValue = httpMethod;
                    return ParseRequestAttribute(attributeData, attributeLocation);
                }
            }

            return true;
        }

        private bool ParseProperties(CancellationToken cancellationToken)
        {
            Debug.Assert(_requestClassDeclarationSymbol != null);
            var classProperties = _requestClassDeclarationSymbol!.GetMembers().Where(s => s.Kind == SymbolKind.Property).ToImmutableArray();

            foreach (ISymbol member in classProperties)
            {
                cancellationToken.ThrowIfCancellationRequested();

                ImmutableArray<AttributeData> attributes = member.GetAttributes();

                if (attributes.Length == 0)
                {
                    // Ignore properties without any attributes.
                    continue;
                }

                if (member is not IPropertySymbol propertySymbol)
                {
                    continue;
                }

                if (!ParseRequestProperty(propertySymbol, attributes, cancellationToken))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ParseRequestProperty(IPropertySymbol propertySymbol, ImmutableArray<AttributeData> attributes, CancellationToken cancellationToken)
        {
            if (!TryParsePropertyAttributes(attributes, cancellationToken, out PropertyAttributeInfo attributeInfo))
                return false;

            bool isRequired = propertySymbol.Type.NullableAnnotation != NullableAnnotation.Annotated;
            PropertyTypeInfo typeInfo = isRequired ? ClassifyPropertyType(propertySymbol.Type) : ClassifyNullablePropertyType(propertySymbol.Type);
            Location? propertyLocation = GetFirstLocation(propertySymbol);

            switch (attributeInfo.Kind)
            {
                case RequestPropertyKind.Parameter:
                    _requestParameters.Add(new RequestParameterGenerationSpecification
                    {
                        Name = propertySymbol.Name,
                        IsRequired = isRequired,
                        IsSimklEnum = typeInfo.IsSimklEnum,
                        SimklEnumTypeName = typeInfo.SimklEnumTypeName,
                        SimklEnumDefaultValue = typeInfo.SimklEnumDefaultValue,
                        SpecialType = typeInfo.SpecialType,
                        UseCacheEfficientDateTime = attributeInfo.UseCacheEfficientDateTime
                    });

                    return true;

                case RequestPropertyKind.Query:
                    return TryAddRequestQuery(propertySymbol.Name, isRequired, typeInfo, attributeInfo, propertyLocation);

                case RequestPropertyKind.Payload:
                    return TrySetRequestPayload(propertySymbol, typeInfo, attributeInfo, propertyLocation);

                default:
                    return true;
            }
        }

        private bool TryAddRequestQuery(string name, bool isRequired, PropertyTypeInfo typeInfo, PropertyAttributeInfo attributeInfo, Location? propertyLocation)
        {
            if (!typeInfo.IsSimklEnum && string.IsNullOrEmpty(attributeInfo.QueryName))
            {
                // Query Name is only optional if property type is not a Simkl enum
                ReportDiagnostic(DiagnosticDescriptors.QueryNameIsRequired, propertyLocation);
                return false;
            }

            _requestQueries.Add(new RequestQueryGenerationSpecification
            {
                Name = name,
                IsRequired = isRequired,
                IsSimklEnum = typeInfo.IsSimklEnum,
                SimklEnumTypeName = typeInfo.SimklEnumTypeName,
                SimklEnumDefaultValue = typeInfo.SimklEnumDefaultValue,
                QueryName = attributeInfo.QueryName,
                SpecialType = typeInfo.SpecialType,
                UseCacheEfficientDateTime = attributeInfo.UseCacheEfficientDateTime
            });

            return true;
        }

        private bool TrySetRequestPayload(IPropertySymbol propertySymbol, PropertyTypeInfo typeInfo, PropertyAttributeInfo attributeInfo, Location? propertyLocation)
        {
            if (_requestPayload != null)
            {
                ReportDiagnostic(DiagnosticDescriptors.RequestPayloadAlreadyDeclared, propertyLocation);
                return false;
            }

            _requestPayload = new RequestPayloadGenerationSpecification
            {
                Name = propertySymbol.Name,
                // A payload is required, if its property is declared with the "required" modifier.
                IsRequired = propertySymbol.IsRequired,
                IsSimklEnum = typeInfo.IsSimklEnum,
                SimklEnumTypeName = typeInfo.SimklEnumTypeName,
                SimklEnumDefaultValue = typeInfo.SimklEnumDefaultValue,
                SpecialType = typeInfo.SpecialType,
                UseCacheEfficientDateTime = attributeInfo.UseCacheEfficientDateTime,
                HasValidateMethod = HasParameterlessValidateMethod(propertySymbol.Type),
                TypeName = propertySymbol.Type.WithNullableAnnotation(NullableAnnotation.NotAnnotated).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
            };

            return true;
        }

        /// <summary>Determines whether the type or one of its base types declares a parameterless, non-generic instance Validate method.</summary>
        private static bool HasParameterlessValidateMethod(ITypeSymbol type)
        {
            for (ITypeSymbol? currentType = type; currentType != null; currentType = currentType.BaseType)
            {
                if (currentType.GetMembers("Validate").OfType<IMethodSymbol>().Any(m => m.Parameters.Length == 0 && m.Arity == 0 && !m.IsStatic))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether a property is a request parameter, query or payload.
        /// Returns <see langword="false" /> and reports a diagnostic, if the property has conflicting attributes.
        /// </summary>
        private bool TryParsePropertyAttributes(ImmutableArray<AttributeData> attributes, CancellationToken cancellationToken, out PropertyAttributeInfo attributeInfo)
        {
            attributeInfo = new PropertyAttributeInfo();

            foreach (AttributeData attributeData in attributes)
            {
                cancellationToken.ThrowIfCancellationRequested();

                RequestPropertyKind attributeKind = GetRequestPropertyKind(attributeData.AttributeClass);

                if (attributeKind == RequestPropertyKind.None)
                    continue;

                DiagnosticDescriptor? conflict = GetAttributeConflict(attributeInfo.Kind, attributeKind);

                if (conflict != null)
                {
                    // The conflicting attribute, where it is applied to the property, not its declaration. The property is declared in
                    // the source of the request class, so its attributes have their syntax.
                    ReportDiagnostic(conflict, attributeData.ApplicationSyntaxReference!.GetSyntax(cancellationToken).GetLocation());
                    return false;
                }

                attributeInfo.Kind = attributeKind;

                if (attributeKind == RequestPropertyKind.Query)
                    attributeInfo.QueryName = GetQueryName(attributeData) ?? attributeInfo.QueryName;

                if (attributeKind != RequestPropertyKind.Payload)
                    attributeInfo.UseCacheEfficientDateTime = GetUseCacheEfficientDateTime(attributeData) ?? attributeInfo.UseCacheEfficientDateTime;
            }

            return true;
        }

        private RequestPropertyKind GetRequestPropertyKind(INamedTypeSymbol? attributeClass)
        {
            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklRequestParameterAttributeType))
                return RequestPropertyKind.Parameter;

            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklRequestQueryAttributeType))
                return RequestPropertyKind.Query;

            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklRequestPayloadAttributeType))
                return RequestPropertyKind.Payload;

            return RequestPropertyKind.None;
        }

        /// <summary>A property can be either a parameter, a query or a payload. Repeating the same attribute is no conflict.</summary>
        private static DiagnosticDescriptor? GetAttributeConflict(RequestPropertyKind currentKind, RequestPropertyKind attributeKind)
        {
            if (currentKind == RequestPropertyKind.None || currentKind == attributeKind)
                return null;

            if (currentKind == RequestPropertyKind.Payload || attributeKind == RequestPropertyKind.Payload)
                return DiagnosticDescriptors.RequestPayloadConflict;

            return DiagnosticDescriptors.RequestAndQueryBothDeclared;
        }

        private static string? GetQueryName(AttributeData attributeData)
        {
            ImmutableArray<TypedConstant> arguments = attributeData.ConstructorArguments;
            string? queryName = arguments.Length > 0 ? arguments[0].Value as string : null;
            return string.IsNullOrWhiteSpace(queryName) ? null : queryName;
        }

        private static bool? GetUseCacheEfficientDateTime(AttributeData attributeData)
        {
            if (TryGetNamedArgument(attributeData, RequestConstants.SimklRequestParameterOrQueryUseCacheEfficientDateTimeName, out TypedConstant constant)
                && constant.Value is bool useCacheEfficientDateTime)
            {
                return useCacheEfficientDateTime;
            }

            return null;
        }

        /// <summary>
        /// Classifies the type of an optional property.
        /// Only <see langword="string" />? and <see cref="Nullable{T}" /> types are supported, other nullable types are not classified.
        /// </summary>
        private static PropertyTypeInfo ClassifyNullablePropertyType(ITypeSymbol type)
        {
            if (type is not INamedTypeSymbol namedType)
                return PropertyTypeInfo.Unclassified;

            if (namedType.ConstructedFrom.SpecialType == SpecialType.System_String)
                return new PropertyTypeInfo { SpecialType = SpecialType.System_String };

            if (namedType.ConstructedFrom.SpecialType == SpecialType.System_Nullable_T && namedType.TypeArguments.Length > 0)
                return ClassifyPropertyType(namedType.TypeArguments[0]);

            return PropertyTypeInfo.Unclassified;
        }

        /// <summary>
        /// Classifies a property type as Simkl enum or special type. Special types get handled in the RequestSourceEmitter.
        /// Enums that are not Simkl enums are not classified.
        /// </summary>
        private static PropertyTypeInfo ClassifyPropertyType(ITypeSymbol type)
        {
            if (type.TypeKind == TypeKind.Enum)
            {
                // The default value is the first member (e.g. "Unspecified"). An enum of metadata also has the special field
                // "value__", which has no constant value.
                string? defaultValue = type.GetMembers().OfType<IFieldSymbol>().FirstOrDefault(field => field.HasConstantValue)?.Name;

                return type.Name.StartsWith("Simkl", StringComparison.InvariantCulture) && defaultValue != null
                    ? new PropertyTypeInfo { IsSimklEnum = true, SimklEnumTypeName = type.Name, SimklEnumDefaultValue = defaultValue }
                    : PropertyTypeInfo.Unclassified;
            }

            if (type.SpecialType != SpecialType.None && type.TypeKind != TypeKind.Error)
                return new PropertyTypeInfo { SpecialType = type.SpecialType };

            return PropertyTypeInfo.Unclassified;
        }

        private static Location? GetFirstLocation(ISymbol symbol)
            => symbol.Locations.Length > 0 ? symbol.Locations[0] : null;

        private enum RequestPropertyKind
        {
            None,
            Parameter,
            Query,
            Payload
        }

        private sealed class PropertyAttributeInfo
        {
            internal RequestPropertyKind Kind { get; set; }

            internal string QueryName { get; set; } = string.Empty;

            internal bool UseCacheEfficientDateTime { get; set; }
        }

        private readonly record struct PropertyTypeInfo
        {
            internal static PropertyTypeInfo Unclassified => new();

            internal bool IsSimklEnum { get; init; }

            internal string SimklEnumTypeName { get; init; }

            internal string SimklEnumDefaultValue { get; init; }

            internal SpecialType SpecialType { get; init; }

            public PropertyTypeInfo()
            {
                SimklEnumTypeName = string.Empty;
                SimklEnumDefaultValue = string.Empty;
                SpecialType = SpecialType.None;
            }
        }

        private RequestGenerationSpecification? CreateSpecification()
            => new()
            {
                Name = _requestClassDeclarationSymbol!.Name,
                Namespace = _requestClassDeclarationSymbol.ContainingNamespace.ToDisplayString(),
                HttpMethodValue = _httpMethodValue,
                UriPath = _uriPath,
                OAuthRequirementValue = _requestOAuthRequirementValue,
                SupportsPagination = _requestSupportsPagination,
                HasOAuthRequirementDefined = _requestHasOAuthRequirementDefined,
                RequestParameters = _requestParameters.ToImmutableEquatableArray(),
                RequestQueries = _requestQueries.ToImmutableEquatableArray(),
                RequestPayload = _requestPayload
            };

        private void ReportDiagnostic(DiagnosticDescriptor descriptor, Location? location)
        {
            Debug.Assert(_requestClassDeclarationLocation != null);

            if (location == null || (location.SourceTree != null && !_knownRequestSymbols.Compilation.ContainsSyntaxTree(location.SourceTree)))
            {
                location = _requestClassDeclarationLocation;
            }

            Diagnostics.Add(DiagnosticInfo.Create(descriptor, location));
        }

        private void GetClassSymbolAndLocation(ClassDeclarationSyntax classDeclaration, SemanticModel semanticModel, CancellationToken cancellationToken)
        {
            _requestClassDeclarationSymbol = semanticModel.GetDeclaredSymbol(classDeclaration, cancellationToken);

            // A null symbol results in a null location, which is asserted below.
            if (_requestClassDeclarationSymbol?.Locations.Length > 0)
            {
                _requestClassDeclarationLocation = _requestClassDeclarationSymbol.Locations[0];
            }

            Debug.Assert(_requestClassDeclarationLocation != null);
        }

        /// <summary>
        /// Gets the name of the <see cref="System.Net.Http.HttpMethod" /> of a request attribute, or <see langword="null" />, if the type is
        /// none of them. It is known from the type, so the attributes can also be declared in a referenced assembly, without their syntax.
        /// </summary>
        private string? GetHttpMethod(INamedTypeSymbol? attributeClass)
        {
            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklGetRequestAttributeType))
                return "Get";

            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklPostRequestAttributeType))
                return "Post";

            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklPutRequestAttributeType))
                return "Put";

            if (SymbolEqualityComparer.Default.Equals(attributeClass, _knownRequestSymbols.SimklDeleteRequestAttributeType))
                return "Delete";

            return null;
        }

        private bool ParseRequestAttribute(AttributeData attributeData, Location attributeLocation)
        {
            ImmutableArray<TypedConstant> constructorArguments = attributeData.ConstructorArguments;
            string? uriPathValue = constructorArguments.Length > 0 ? constructorArguments[0].Value as string : null;

            if (string.IsNullOrEmpty(uriPathValue))
            {
                ReportDiagnostic(DiagnosticDescriptors.InvalidRequestUriPathValue, attributeLocation);
                return false;
            }
            else
            {
                _uriPath = uriPathValue!;
            }

            if (TryGetNamedArgument(attributeData, RequestConstants.SimklRequestPropertySupportsPaginationName, out TypedConstant supportsPaginationConstant)
                && supportsPaginationConstant.Value is bool supportsPagination)
            {
                _requestSupportsPagination = supportsPagination;
            }

            // Without the values of the OAuth requirement, the request keeps the default of its base class.
            if (_knownRequestSymbols.SimklOAuthRequirementValues.Count > 0)
                ParseOAuthRequirement(attributeData);

            return true;
        }

        private void ParseOAuthRequirement(AttributeData attributeData)
        {
            if (!TryGetNamedArgument(attributeData, RequestConstants.SimklRequestPropertyOAuthRequirementName, out TypedConstant oauthRequirementConstant))
            {
                // If not defined, use first value ("NotRequired") as default.
                _requestHasOAuthRequirementDefined = true;
                _requestOAuthRequirementValue = _knownRequestSymbols.SimklOAuthRequirementValues[0].Name;
                return;
            }

            if (!SymbolEqualityComparer.Default.Equals(oauthRequirementConstant.Type, _knownRequestSymbols.SimklOAuthRequirementEnumType)
                || oauthRequirementConstant.Value is not int requirementValue)
            {
                return;
            }

            _requestHasOAuthRequirementDefined = true;

            IFieldSymbol? enumField = _knownRequestSymbols.SimklOAuthRequirementValues
                .FirstOrDefault(x => x.ConstantValue is int enumValue && enumValue == requirementValue);

            if (enumField != null)
                _requestOAuthRequirementValue = enumField.Name;
        }

        /// <summary>
        /// Gets a named argument of an attribute. Unlike a dictionary of the named arguments, it doesn't throw for an argument,
        /// which is set twice in invalid code: the compiler reports it, while the generator still runs.
        /// </summary>
        private static bool TryGetNamedArgument(AttributeData attributeData, string name, out TypedConstant value)
        {
            foreach (KeyValuePair<string, TypedConstant> namedArgument in attributeData.NamedArguments)
            {
                if (namedArgument.Key == name)
                {
                    value = namedArgument.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}
