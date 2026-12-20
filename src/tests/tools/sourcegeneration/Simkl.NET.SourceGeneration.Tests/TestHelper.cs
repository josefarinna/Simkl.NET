using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;

namespace SimklNET.SourceGeneration
{
    internal enum RequestTestType
    {
        None,
        DeleteRequest,
        GetRequest,
        PostRequest,
        PutRequest
    }

    internal sealed class TestHelper
    {
        private const string SolutionRootDirectory = "../../../../../../..";
        private const string SimklNETLibraryRootDirectory = $"{SolutionRootDirectory}/libs/Simkl.NET";
        private const string SimklRequestAttributesDirectory = $"{SimklNETLibraryRootDirectory}/Internal/Attributes/Requests";
        private const string SimklDeleteRequestSourceFile = $"{SimklRequestAttributesDirectory}/SimklDeleteRequestAttribute.cs";
        private const string SimklGetRequestSourceFile = $"{SimklRequestAttributesDirectory}/SimklGetRequestAttribute.cs";
        private const string SimklPostRequestSourceFile = $"{SimklRequestAttributesDirectory}/SimklPostRequestAttribute.cs";
        private const string SimklPutRequestSourceFile = $"{SimklRequestAttributesDirectory}/SimklPutRequestAttribute.cs";

        private const string GlobalUsings = """
            global using System;
            global using System.Collections.Generic;
            global using System.IO;
            global using System.Linq;
            global using System.Net.Http;
            global using System.Threading;
            global using System.Threading.Tasks;
            global using SimklNET;
            """;

        // The generated requests derive from the internal RequestBase of the library and override its internal members, which only
        // the library itself can do: in the tests, the request is compiled in another assembly, so these errors are expected.
        private static readonly HashSet<string> s_crossAssemblyAccessibilityDiagnostics = ["CS0053", "CS0060", "CS0115", "CS9032"];

        internal static Task Verify<T>(string subDirectory, string compilationName, string source,
                                       RequestTestType requestTestType = RequestTestType.None,
                                       string customFilename = "") where T : IIncrementalGenerator, new()
        {
            Compilation compilation = CreateCompilation(compilationName, source, requestTestType);

            var generator = new T();
            GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

            driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);

            // The generated code must compile without errors and warnings (e.g. a non-nullable property without a value).
            string[] generatedCodeDiagnostics =
            [
                .. outputCompilation.GetDiagnostics()
                    .Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning
                        && diagnostic.Location.SourceTree != null
                        && !compilation.ContainsSyntaxTree(diagnostic.Location.SourceTree)
                        && !s_crossAssemblyAccessibilityDiagnostics.Contains(diagnostic.Id))
                    .Select(diagnostic => diagnostic.ToString())
            ];

            generatedCodeDiagnostics.ShouldBeEmpty();

            SettingsTask result = Verifier.Verify(driver);
            result.UseDirectory($"Snapshots/{GetSnapshotSubDirectory(subDirectory, requestTestType)}");

            if (!string.IsNullOrWhiteSpace(customFilename))
            {
                result.UseFileName(customFilename);
            }

            return result.ScrubLines(static x => x.StartsWith("//HintName", StringComparison.InvariantCulture));
        }

        internal static Compilation CreateCompilation(string compilationName, string source, RequestTestType requestTestType = RequestTestType.None)
        {
            IEnumerable<PortableExecutableReference> references = new[]
            {
                // Reference for this test project
                MetadataReference.CreateFromFile(typeof(TestHelper).Assembly.Location),

                // Reference for the Simkl library containing the attributes
                MetadataReference.CreateFromFile(typeof(SimklClient).Assembly.Location)
            };

            // The implicit usings of the library, where the generated code is compiled, and its namespace.
            var syntaxTrees = new List<SyntaxTree> { CSharpSyntaxTree.ParseText(source), CSharpSyntaxTree.ParseText(GlobalUsings) };

            if (requestTestType != RequestTestType.None)
            {
                // The request source generator looks up "DeclaringSyntaxReferences" for the attribute classes,
                // which is empty if the assembly is only added as MetadataReference, because the locations
                // of the attribute symbols are empty and their syntax trees are null.
                // To fix this, it is necessary to add the attributes syntax trees explicitly to the compilation.

                // NOTE: It's odd that adding all syntax trees at once still results in empty "DeclaringSyntaxReferences".
                //       Therefore only add the actual needed syntax tree for the specific request test case.
                syntaxTrees.Add(CSharpSyntaxTree.ParseText(File.ReadAllText(GetRequestAttributeSourceFile(requestTestType))));
            }

            // Simkl attributes are only accessible internally.
            // Set compilation options to import all symbols.
            CSharpCompilationOptions options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                .WithMetadataImportOptions(MetadataImportOptions.All)
                .WithNullableContextOptions(NullableContextOptions.Enable);

            // Fine tune binder flags accessibility.
            // Because "TopLevelBinderFlags" is not public, use some reflection trickery.
            PropertyInfo? topLevelBinderFlagsProperty = typeof(CSharpCompilationOptions)
                .GetProperty("TopLevelBinderFlags", BindingFlags.Instance | BindingFlags.NonPublic);

            topLevelBinderFlagsProperty?.SetValue(options, (uint)1 << 22);

            var compilation = CSharpCompilation.Create(
                assemblyName: compilationName,
                syntaxTrees: syntaxTrees,
                references: references, options: options);

            // All assemblies of the runtime, like a project has them (e.g. System.Text.Json for the JSON converters of the enums).
            var runtimeReferences = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Where(path => !path.EndsWith(Path.GetFileName(typeof(SimklClient).Assembly.Location), StringComparison.OrdinalIgnoreCase)
                    && !path.EndsWith(Path.GetFileName(typeof(TestHelper).Assembly.Location), StringComparison.OrdinalIgnoreCase))
                .Select(path => MetadataReference.CreateFromFile(path))
                .Cast<MetadataReference>()
                .ToList();

            return compilation.AddReferences(runtimeReferences);
        }

        private static string GetRequestAttributeSourceFile(RequestTestType requestTestType)
            => requestTestType switch
            {
                RequestTestType.DeleteRequest => SimklDeleteRequestSourceFile,
                RequestTestType.GetRequest => SimklGetRequestSourceFile,
                RequestTestType.PostRequest => SimklPostRequestSourceFile,
                RequestTestType.PutRequest => SimklPutRequestSourceFile,
                _ => throw new ArgumentOutOfRangeException(nameof(requestTestType))
            };

        private static string GetSnapshotSubDirectory(string subDirectory, RequestTestType requestTestType)
            => requestTestType switch
            {
                RequestTestType.DeleteRequest => $"{subDirectory}/Delete",
                RequestTestType.GetRequest => $"{subDirectory}/Get",
                RequestTestType.PostRequest => $"{subDirectory}/Post",
                RequestTestType.PutRequest => $"{subDirectory}/Put",
                _ => subDirectory
            };    }
}
