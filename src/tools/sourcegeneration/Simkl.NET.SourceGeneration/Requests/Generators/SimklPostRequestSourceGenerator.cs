using Microsoft.CodeAnalysis;

namespace SimklNET.SourceGeneration.Requests
{
    [Generator]
    public sealed class SimklPostRequestSourceGenerator : SimklRequestSourceGeneratorBase, IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context) => InitializeGenerator(context);

        protected override IncrementalValuesProvider<RequestGenerationSpecificationTuple> CombineAndSelectRequestsWithAttribute(
            IncrementalGeneratorInitializationContext context)
            => CombineAndSelectRequestsWithAttribute(context, RequestConstants.FullSimklPostRequestAttributeName,
                RequestConstants.TrackingNames.InitialPostRequestsExtraction, RequestConstants.TrackingNames.FilteredPostRequests);
    }
}
