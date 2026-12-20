using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklGetRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
            => InitializeGenerator(context, RequestConstants.FullSimklGetRequestAttributeName, RequestConstants.TrackingNames.ParsedGetRequests);
    }
}