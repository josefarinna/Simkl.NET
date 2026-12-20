global using RequestGenerationSpecificationTuple =
    (SimklNET.SourceGeneration.Requests.RequestGenerationSpecification? RequestGenerationSpecification,
        SimklNET.SourceGeneration.Models.ImmutableEquatableArray<SimklNET.SourceGeneration.Models.DiagnosticInfo> Diagnostics);

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Requests
{
    public abstract class SimklRequestSourceGeneratorBase
    {
        protected static void InitializeGenerator(IncrementalGeneratorInitializationContext context, string requestAttributeName, string trackingName)
        {
            // The request is parsed in the transform, so that the pipeline only holds the specification and the diagnostics,
            // which are equal by value: no syntax node, semantic model or compilation, which would change on every edit.
            IncrementalValuesProvider<RequestGenerationSpecificationTuple> requestGenerationSpecifications = context.SyntaxProvider
                .ForAttributeWithMetadataName(requestAttributeName,
                    static (syntaxNode, _) => syntaxNode is ClassDeclarationSyntax,
                    static (attributeContext, cancellationToken) => ParseClassDeclaration(attributeContext, cancellationToken))
                .WithTrackingName(trackingName);

            context.RegisterSourceOutput(requestGenerationSpecifications, ReportDiagnosticsAndEmitSource);
        }

        private static RequestGenerationSpecificationTuple ParseClassDeclaration(GeneratorAttributeSyntaxContext attributeContext,
            CancellationToken cancellationToken)
        {
            // The known symbols resolve their types lazily, so each transform has its own instance.
            var parser = new SimklRequestParser(new KnownRequestSymbols(attributeContext.SemanticModel.Compilation));

            RequestGenerationSpecification? requestGenerationSpecification = parser.Parse(
                (ClassDeclarationSyntax)attributeContext.TargetNode, attributeContext.SemanticModel, cancellationToken);

            return (requestGenerationSpecification, parser.Diagnostics.ToImmutableEquatableArray());
        }

        private static void ReportDiagnosticsAndEmitSource(SourceProductionContext sourceProductionContext, RequestGenerationSpecificationTuple input)
        {
            foreach (DiagnosticInfo diagnosticInfo in input.Diagnostics)
            {
                sourceProductionContext.ReportDiagnostic(diagnosticInfo.CreateDiagnostic());
            }

            if (input.RequestGenerationSpecification == null)
            {
                return;
            }

            RequestSourceEmitter requestSourceEmitter = new(sourceProductionContext);
            requestSourceEmitter.Emit(input.RequestGenerationSpecification);
        }
    }
}