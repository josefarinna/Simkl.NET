using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklGetRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context) => InitializeGenerator(context);

        protected override IncrementalValuesProvider<RequestGenerationSpecificationTuple> CombineAndSelectRequestsWithAttribute(
            IncrementalGeneratorInitializationContext context)
            => CombineAndSelectRequestsWithAttribute(context, RequestConstants.FullSimklGetRequestAttributeName,
                RequestConstants.TrackingNames.InitialGetRequestsExtraction, RequestConstants.TrackingNames.FilteredGetRequests);
    }
}
