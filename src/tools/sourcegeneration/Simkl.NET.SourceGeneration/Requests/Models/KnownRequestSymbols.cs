using Microsoft.CodeAnalysis;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Requests
{
    public sealed class KnownRequestSymbols : KnownSymbols
    {
        private OptionalValue<INamedTypeSymbol?> _simklOAuthRequirementEnumType;
        private OptionalValue<INamedTypeSymbol?> _simklGetRequestAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklPostRequestAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklPutRequestAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklDeleteRequestAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklExtendedInfoEnumType;
        private OptionalValue<INamedTypeSymbol?> _simklRequestParameterAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklRequestQueryAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklRequestPayloadAttributeType;

        public INamedTypeSymbol? SimklOAuthRequirementEnumType
            => GetOrResolveType(RequestConstants.FullSimklOAuthRequirementName, ref _simklOAuthRequirementEnumType);

        public INamedTypeSymbol? SimklGetRequestAttributeType
            => GetOrResolveType(RequestConstants.FullSimklGetRequestAttributeName, ref _simklGetRequestAttributeType);

        public INamedTypeSymbol? SimklPostRequestAttributeType
            => GetOrResolveType(RequestConstants.FullSimklPostRequestAttributeName, ref _simklPostRequestAttributeType);

        public INamedTypeSymbol? SimklPutRequestAttributeType
            => GetOrResolveType(RequestConstants.FullSimklPutRequestAttributeName, ref _simklPutRequestAttributeType);

        public INamedTypeSymbol? SimklDeleteRequestAttributeType
            => GetOrResolveType(RequestConstants.FullSimklDeleteRequestAttributeName, ref _simklDeleteRequestAttributeType);

        public INamedTypeSymbol? SimklExtendedInfoEnumType
            => GetOrResolveType(RequestConstants.FullSimklExtendedInfoName, ref _simklExtendedInfoEnumType);

        public INamedTypeSymbol? SimklRequestParameterAttributeType
            => GetOrResolveType(RequestConstants.FullSimklRequestParameterAttributeName, ref _simklRequestParameterAttributeType);

        public INamedTypeSymbol? SimklRequestQueryAttributeType
            => GetOrResolveType(RequestConstants.FullSimklRequestQueryAttributeName, ref _simklRequestQueryAttributeType);

        public INamedTypeSymbol? SimklRequestPayloadAttributeType
            => GetOrResolveType(RequestConstants.FullSimklRequestPayloadAttributeName, ref _simklRequestPayloadAttributeType);

        public List<IFieldSymbol> SimklOAuthRequirementValues { get; } = [];

        public KnownRequestSymbols(Compilation compilation) : base(compilation)
        {
            if (SimklOAuthRequirementEnumType != null)
            {
                foreach (ISymbol enumMember in SimklOAuthRequirementEnumType.GetMembers())
                {
                    if (enumMember is not IFieldSymbol enumField || enumField.ConstantValue == null)
                    {
                        continue;
                    }

                    SimklOAuthRequirementValues.Add(enumField);
                }
            }
        }
    }
}
