using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklPutRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
            => InitializeGenerator(context, RequestConstants.FullSimklPutRequestAttributeName, RequestConstants.TrackingNames.ParsedPutRequests);
    }
}