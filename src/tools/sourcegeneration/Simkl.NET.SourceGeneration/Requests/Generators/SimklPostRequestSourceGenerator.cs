using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklPostRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
            => InitializeGenerator(context, RequestConstants.FullSimklPostRequestAttributeName, RequestConstants.TrackingNames.ParsedPostRequests);
    }
}