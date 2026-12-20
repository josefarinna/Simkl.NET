using System.Collections;
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SimklNET.SourceGeneration.Enums;
using SimklNET.SourceGeneration.Requests;

namespace SimklNET.SourceGeneration
{
    /// <summary>
    /// Checks that the generators are incremental: their pipeline holds only values, which are equal by value, so that an edit,
    /// which doesn't change the parsed enum or request, reuses the generated source instead of emitting it again.
    /// </summary>
    public sealed class IncrementalGenerationTests
    {
        private const string EnumSource = """
            using SimklNET;

            namespace SourceGeneraterTestNamespace
            {
                [SimklEnum]
                public enum TestEnum
                {
                    Unspecified,
                    First,
                    Second
                }
            }
            """;

        private const string RequestSource = """
            using SimklNET;

            namespace SourceGeneraterTestNamespace
            {
                [SimklREQUEST_TYPERequest("shows/{id}")]
                public sealed partial class TestRequest
                {
                    [SimklRequestParameter]
                    internal uint ID { get; set; }

                    [SimklRequestQuery("limit")]
                    internal uint? Limit { get; set; }
                }
            }
            """;

        // Types, which keep a compilation alive or change with every edit, and aren't equal by value.
        private static readonly Type[] s_forbiddenTypes =
            [typeof(Compilation), typeof(SemanticModel), typeof(SyntaxNode), typeof(SyntaxTree), typeof(ISymbol), typeof(Location)];

        private static readonly HashSet<string> s_roslynStepNames =
        [
            .. new[] { typeof(WellKnownGeneratorInputs), typeof(WellKnownGeneratorOutputs) }
                .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
                .Select(field => (string)field.GetValue(null)!)
        ];

        public static TheoryData<string> RequestTypes => ["Get", "Post", "Put", "Delete"];

        [Fact]
        public void TestEnumGeneratorCachesOutputs()
            => AssertCachesOutputs(new SimklEnumSourceGenerator(), "ParsedEnums", TestHelper.CreateCompilation("Incremental.Enum", EnumSource));

        [Theory]
        [MemberData(nameof(RequestTypes))]
        public void TestRequestGeneratorCachesOutputs(string requestType)
        {
            (IIncrementalGenerator generator, RequestTestType testType) = requestType switch
            {
                "Get" => ((IIncrementalGenerator)new SimklGetRequestSourceGenerator(), RequestTestType.GetRequest),
                "Post" => (new SimklPostRequestSourceGenerator(), RequestTestType.PostRequest),
                "Put" => (new SimklPutRequestSourceGenerator(), RequestTestType.PutRequest),
                _ => (new SimklDeleteRequestSourceGenerator(), RequestTestType.DeleteRequest)
            };

            Compilation compilation = TestHelper.CreateCompilation("Incremental.Request", RequestSource.Replace("REQUEST_TYPE", requestType), testType);
            AssertCachesOutputs(generator, $"Parsed{requestType}Requests", compilation);
        }

        private static void AssertCachesOutputs(IIncrementalGenerator generator, string trackingName, Compilation compilation)
        {
            GeneratorDriver driver = CSharpGeneratorDriver.Create(
                [generator.AsSourceGenerator()],
                driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

            driver = driver.RunGenerators(compilation, TestContext.Current.CancellationToken);
            GeneratorRunResult firstResult = driver.GetRunResult().Results.ShouldHaveSingleItem();

            firstResult.Exception.ShouldBeNull();
            firstResult.GeneratedSources.ShouldNotBeEmpty();

            firstResult.TrackedSteps.ShouldContainKey(trackingName);

            // Every step of the generator, not the steps of Roslyn: its inputs (like the compilation) and the internal steps of
            // ForAttributeWithMetadataName, which hold the syntax.
            foreach (KeyValuePair<string, ImmutableArray<IncrementalGeneratorRunStep>> steps in firstResult.TrackedSteps
                .Where(steps => !s_roslynStepNames.Contains(steps.Key) && !steps.Key.Contains("_ForAttribute", StringComparison.Ordinal)))
            {
                foreach ((object value, _) in steps.Value.SelectMany(step => step.Outputs))
                    AssertHasNoForbiddenTypes(value, steps.Key);
            }

            // Another file is added.
            Compilation withOtherFile = compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("internal sealed class Unrelated { }"));
            AssertOutputsAreCached(ref driver, withOtherFile, trackingName);

            // The file of the enum or request is edited, without changing what it declares.
            SyntaxTree sourceTree = withOtherFile.SyntaxTrees.First();
            SyntaxTree editedTree = sourceTree.WithChangedText(sourceTree.GetText(TestContext.Current.CancellationToken)
                .WithChanges(new Microsoft.CodeAnalysis.Text.TextChange(new Microsoft.CodeAnalysis.Text.TextSpan(0, 0), "// A comment.\n")));

            AssertOutputsAreCached(ref driver, withOtherFile.ReplaceSyntaxTree(sourceTree, editedTree), trackingName);
        }

        // The enum or request is parsed again, but its specification is equal, so nothing is emitted again.
        private static void AssertOutputsAreCached(ref GeneratorDriver driver, Compilation compilation, string trackingName)
        {
            driver = driver.RunGenerators(compilation, TestContext.Current.CancellationToken);
            GeneratorRunResult result = driver.GetRunResult().Results.ShouldHaveSingleItem();

            IncrementalStepRunReason[] parsedReasons =
                [.. result.TrackedSteps[trackingName].SelectMany(step => step.Outputs).Select(output => output.Reason)];

            parsedReasons.ShouldNotBeEmpty();
            parsedReasons.ShouldAllBe(reason => reason == IncrementalStepRunReason.Unchanged || reason == IncrementalStepRunReason.Cached);

            IncrementalStepRunReason[] outputReasons =
                [.. result.TrackedOutputSteps.SelectMany(step => step.Value).SelectMany(step => step.Outputs).Select(output => output.Reason)];

            outputReasons.ShouldNotBeEmpty();
            outputReasons.ShouldAllBe(reason => reason == IncrementalStepRunReason.Cached);
        }

        private static void AssertHasNoForbiddenTypes(object? value, string path)
        {
            if (value is null || value is string || value.GetType().IsPrimitive || value.GetType().IsEnum)
                return;

            Type type = value.GetType();
            s_forbiddenTypes.ShouldNotContain(forbiddenType => forbiddenType.IsAssignableFrom(type), $"{path} is a {type.Name}");

            if (value is ITuple tuple)
            {
                for (int i = 0; i < tuple.Length; i++)
                    AssertHasNoForbiddenTypes(tuple[i], $"{path}.Item{i + 1}");
            }
            else if (value is IEnumerable items)
            {
                int index = 0;

                foreach (object? item in items)
                    AssertHasNoForbiddenTypes(item, $"{path}[{index++}]");
            }
            else if (type.Namespace?.StartsWith("SimklNET.SourceGeneration", StringComparison.Ordinal) == true)
            {
                foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.GetIndexParameters().Length == 0))
                    AssertHasNoForbiddenTypes(property.GetValue(value), $"{path}.{property.Name}");
            }
        }
    }
}