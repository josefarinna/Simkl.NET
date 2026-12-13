using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SimklNET.SourceGeneration.Models;

using EnumDeclarationSyntaxTuple =
    ((Microsoft.CodeAnalysis.CSharp.Syntax.EnumDeclarationSyntax ContextClass, Microsoft.CodeAnalysis.SemanticModel SemanticModel) EnumDeclarationContext,
    SimklNET.SourceGeneration.Enums.KnownEnumSymbols KnownEnumSymbols);

using EnumGenerationSpecificationTuple =
    (SimklNET.SourceGeneration.Enums.EnumGenerationSpecification? EnumGenerationSpecification,
        SimklNET.SourceGeneration.Models.ImmutableEquatableArray<SimklNET.SourceGeneration.Models.DiagnosticInfo> Diagnostics);

namespace SimklNET.SourceGeneration.Enums
{
    [Generator]
    public sealed class SimklEnumSourceGenerator : IIncrementalGenerator
    {
        private IncrementalValueProvider<KnownEnumSymbols> _knownEnumTypeSymbols;

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            _knownEnumTypeSymbols = context.CompilationProvider.Select(static (compilation, _) => new KnownEnumSymbols(compilation));

            IncrementalValuesProvider<EnumGenerationSpecificationTuple> enumGenerationSpecifications =
                CombineAndSelectEnumsWithAttribute(context);

            context.RegisterSourceOutput(enumGenerationSpecifications, ReportDiagnosticsAndEmitSource);
        }

        private IncrementalValuesProvider<EnumGenerationSpecificationTuple> CombineAndSelectEnumsWithAttribute(
            IncrementalGeneratorInitializationContext context)
            => context.SyntaxProvider
                .ForAttributeWithMetadataName(EnumConstants.FullSimklEnumAttributeName,
                    static (syntaxNode, _) => syntaxNode is EnumDeclarationSyntax,
                    (context, _) => (ContextClass: (EnumDeclarationSyntax)context.TargetNode, context.SemanticModel))
                .WithTrackingName(EnumConstants.TrackingNames.InitialEnumExtraction)
                .Combine(_knownEnumTypeSymbols)
                .Select(ParseEnumDeclaration)
                .WithTrackingName(EnumConstants.TrackingNames.FilteredEnums);

        private static EnumGenerationSpecificationTuple ParseEnumDeclaration(EnumDeclarationSyntaxTuple enumDeclarationInput, CancellationToken cancellationToken)
        {
            SimklEnumDeclarationParser parser = new(enumDeclarationInput.KnownEnumSymbols);

            EnumGenerationSpecification? enumGenerationSpecification =
                parser.ParseSimklEnumDeclaration(enumDeclarationInput.EnumDeclarationContext.ContextClass, enumDeclarationInput.EnumDeclarationContext.SemanticModel, cancellationToken);

            var diagnostics = parser.Diagnostics.ToImmutableEquatableArray();
            return (enumGenerationSpecification, diagnostics);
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
