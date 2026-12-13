using Microsoft.CodeAnalysis;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Enums
{
    public sealed class KnownEnumSymbols(Compilation compilation) : KnownSymbols(compilation)
    {
        private OptionalValue<INamedTypeSymbol?> _simklEnumAttributeType;
        private OptionalValue<INamedTypeSymbol?> _simklEnumMemberAttributeType;

        public INamedTypeSymbol? SimklEnumAttributeType
            => GetOrResolveType(EnumConstants.FullSimklEnumAttributeName, ref _simklEnumAttributeType);

        public INamedTypeSymbol? SimklEnumMemberAttributeType
            => GetOrResolveType(EnumConstants.FullSimklEnumMemberAttributeName, ref _simklEnumMemberAttributeType);
    }
}
