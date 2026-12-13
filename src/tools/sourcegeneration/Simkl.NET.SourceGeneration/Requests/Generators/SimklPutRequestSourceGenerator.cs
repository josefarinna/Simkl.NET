using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklPutRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context) => InitializeGenerator(context);

        protected override IncrementalValuesProvider<RequestGenerationSpecificationTuple> CombineAndSelectRequestsWithAttribute(
            IncrementalGeneratorInitializationContext context)
            => CombineAndSelectRequestsWithAttribute(context, RequestConstants.FullSimklPutRequestAttributeName,
                RequestConstants.TrackingNames.InitialPutRequestsExtraction, RequestConstants.TrackingNames.FilteredPutRequests);
    }
}
