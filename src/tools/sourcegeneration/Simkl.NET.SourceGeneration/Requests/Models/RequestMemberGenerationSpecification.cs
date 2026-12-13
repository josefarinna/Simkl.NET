using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    public abstract record RequestMemberGenerationSpecification
    {
        public required string Name { get; init; }

        public required bool IsRequired { get; init; }

        public required bool IsSimklEnum { get; init; }

        public required string SimklEnumTypeName { get; init; }

        public required string SimklEnumDefaultValue { get; init; }

        public required SpecialType SpecialType { get; init; }

        public required bool UseCacheEfficientDateTime { get; init; }
    }
}
