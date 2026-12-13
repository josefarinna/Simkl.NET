namespace SimklNET.SourceGeneration.Enums
{
    public sealed record EnumMemberGenerationSpecification
    {
        public required string Name { get; init; }

        public required bool HasSimklEnumMemberAttribute { get; init; }

        public required string JsonValue { get; init; }

        public required string UriValue { get; init; }

        public required string DisplayName { get; init; }
    }
}
