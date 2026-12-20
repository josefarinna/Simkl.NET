namespace SimklNET.SourceGeneration.Requests
{
    public sealed record RequestPayloadGenerationSpecification : RequestMemberGenerationSpecification
    {
        public required bool HasValidateMethod { get; init; }

        /// <summary>The fully qualified, declared type of the payload, without a nullable annotation, which selects its serializer context.</summary>
        public required string TypeName { get; init; }
    }
}
