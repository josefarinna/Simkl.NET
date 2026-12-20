using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SimklNET.SourceGeneration.Models;

using EnumGenerationSpecificationTuple =
    (SimklNET.SourceGeneration.Enums.EnumGenerationSpecification? EnumGenerationSpecification,
        SimklNET.SourceGeneration.Models.ImmutableEquatableArray<SimklNET.SourceGeneration.Models.DiagnosticInfo> Diagnostics);

namespace SimklNET.SourceGeneration.Enums
{
    [Generator]
    public sealed class SimklEnumSourceGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // The enum is parsed in the transform, so that the pipeline only holds the specification and the diagnostics,
            // which are equal by value: no syntax node, semantic model or compilation, which would change on every edit.
            IncrementalValuesProvider<EnumGenerationSpecificationTuple> enumGenerationSpecifications = context.SyntaxProvider
                .ForAttributeWithMetadataName(EnumConstants.FullSimklEnumAttributeName,
                    static (syntaxNode, _) => syntaxNode is EnumDeclarationSyntax,
                    static (attributeContext, cancellationToken) => ParseEnumDeclaration(attributeContext, cancellationToken))
                .WithTrackingName(EnumConstants.TrackingNames.ParsedEnums);

            context.RegisterSourceOutput(enumGenerationSpecifications, ReportDiagnosticsAndEmitSource);
        }

        private static EnumGenerationSpecificationTuple ParseEnumDeclaration(GeneratorAttributeSyntaxContext attributeContext,
            CancellationToken cancellationToken)
        {
            // The known symbols resolve their types lazily, so each transform has its own instance.
            SimklEnumDeclarationParser parser = new(new KnownEnumSymbols(attributeContext.SemanticModel.Compilation));

            EnumGenerationSpecification? enumGenerationSpecification = parser.ParseSimklEnumDeclaration(
                (EnumDeclarationSyntax)attributeContext.TargetNode, attributeContext.SemanticModel, cancellationToken);

            return (enumGenerationSpecification, parser.Diagnostics.ToImmutableEquatableArray());
        }

        private static void ReportDiagnosticsAndEmitSource(SourceProductionContext sourceProductionContext, EnumGenerationSpecificationTuple input)
        {
            foreach (DiagnosticInfo diagnosticInfo in input.Diagnostics)
            {
                sourceProductionContext.ReportDiagnostic(diagnosticInfo.CreateDiagnostic());
            }

            if (input.EnumGenerationSpecification == null)
            {
                return;
            }

            var enumSourceEmitter = new EnumSourceEmitter(sourceProductionContext);
            enumSourceEmitter.Emit(input.EnumGenerationSpecification);
        }
    }
}