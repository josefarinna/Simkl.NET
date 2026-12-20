using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklDeleteRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
            => InitializeGenerator(context, RequestConstants.FullSimklDeleteRequestAttributeName, RequestConstants.TrackingNames.ParsedDeleteRequests);
    }
}