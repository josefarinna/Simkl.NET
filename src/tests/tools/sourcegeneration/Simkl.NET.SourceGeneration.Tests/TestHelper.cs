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
            Compilation compilation = CreateCompilation(compilationName, source);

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

        internal static Compilation CreateCompilation(string compilationName, string source)
        {
            IEnumerable<PortableExecutableReference> references = new[]
            {
                // Reference for this test project
                MetadataReference.CreateFromFile(typeof(TestHelper).Assembly.Location),

                // Reference for the Simkl library containing the attributes
                MetadataReference.CreateFromFile(typeof(SimklClient).Assembly.Location)
            };

            // The implicit usings of the library, where the generated code is compiled, and its namespace. The attributes come from
            // the reference of the library: the generators find them by their metadata name.
            var syntaxTrees = new List<SyntaxTree> { CSharpSyntaxTree.ParseText(source), CSharpSyntaxTree.ParseText(GlobalUsings) };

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

        private static string GetSnapshotSubDirectory(string subDirectory, RequestTestType requestTestType)
            => requestTestType switch
            {
                RequestTestType.DeleteRequest => $"{subDirectory}/Delete",
                RequestTestType.GetRequest => $"{subDirectory}/Get",
                RequestTestType.PostRequest => $"{subDirectory}/Post",
                RequestTestType.PutRequest => $"{subDirectory}/Put",
                _ => subDirectory
            };
    }
}
