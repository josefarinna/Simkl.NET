namespace SimklNET.SourceGeneration.Enums
{
    public sealed record EnumMemberGenerationSpecification
    {
        public required string Name { get; init; }

        /// <summary>The value of the member as a literal of <see langword="long" />, or <see langword="null" />, if it doesn't fit.</summary>
        public required string? NumericValue { get; init; }

        /// <summary>Whether the value of the member is a single bit, i.e. a flag, which is not a combination of other flags.</summary>
        public required bool IsSingleBit { get; init; }

        public required bool HasSimklEnumMemberAttribute { get; init; }

        public required string JsonValue { get; init; }

        public required string UriValue { get; init; }

        public required string DisplayName { get; init; }
    }
}
