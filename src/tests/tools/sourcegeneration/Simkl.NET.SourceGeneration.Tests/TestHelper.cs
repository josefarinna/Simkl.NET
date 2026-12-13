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

        internal static Task Verify<T>(string subDirectory, string compilationName, string source,
                                       RequestTestType requestTestType = RequestTestType.None,
                                       string customFilename = "") where T : IIncrementalGenerator, new()
        {
            IEnumerable<PortableExecutableReference> references = new[]
            {
                // Reference for this test project
                MetadataReference.CreateFromFile(typeof(TestHelper).Assembly.Location),

                // Reference for the Simkl library containing the attributes
                MetadataReference.CreateFromFile(typeof(SimklClient).Assembly.Location)
            };

            var syntaxTrees = new List<SyntaxTree>();

            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(source);
            syntaxTrees.Add(syntaxTree);

            if (requestTestType != RequestTestType.None)
            {
                // The request source generator looks up "DeclaringSyntaxReferences" for the attribute classes,
                // which is empty if the assembly is only added as MetadataReference, because the locations
                // of the attribute symbols are empty and their syntax trees are null.
                // To fix this, it is necessary to add the attributes syntax trees explicitly to the compilation.

                // NOTE: It's odd that adding all syntax trees at once still results in empty "DeclaringSyntaxReferences".
                //       Therefore only add the actual needed syntax tree for the specific request test case.

                switch (requestTestType)
                {
                    case RequestTestType.DeleteRequest:
                        SyntaxTree deleteRequestSyntaxTree = CSharpSyntaxTree.ParseText(File.ReadAllText(SimklDeleteRequestSourceFile));
                        syntaxTrees.Add(deleteRequestSyntaxTree);
                        subDirectory = $"{subDirectory}/Delete";
                        break;
                    case RequestTestType.GetRequest:
                        SyntaxTree getRequestSyntaxTree = CSharpSyntaxTree.ParseText(File.ReadAllText(SimklGetRequestSourceFile));
                        syntaxTrees.Add(getRequestSyntaxTree);
                        subDirectory = $"{subDirectory}/Get";
                        break;
                    case RequestTestType.PostRequest:
                        SyntaxTree postRequestSyntaxTree = CSharpSyntaxTree.ParseText(File.ReadAllText(SimklPostRequestSourceFile));
                        syntaxTrees.Add(postRequestSyntaxTree);
                        subDirectory = $"{subDirectory}/Post";
                        break;
                    case RequestTestType.PutRequest:
                        SyntaxTree putRequestSyntaxTree = CSharpSyntaxTree.ParseText(File.ReadAllText(SimklPutRequestSourceFile));
                        syntaxTrees.Add(putRequestSyntaxTree);
                        subDirectory = $"{subDirectory}/Put";
                        break;
                }
            }

            // Simkl attributes are only accessible internally.
            // Set compilation options to import all symbols.
            CSharpCompilationOptions options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                .WithMetadataImportOptions(MetadataImportOptions.All);

            // Fine tune binder flags accessibility.
            // Because "TopLevelBinderFlags" is not public, use some reflection trickery.
            PropertyInfo? topLevelBinderFlagsProperty = typeof(CSharpCompilationOptions)
                .GetProperty("TopLevelBinderFlags", BindingFlags.Instance | BindingFlags.NonPublic);

            topLevelBinderFlagsProperty?.SetValue(options, (uint)1 << 22);

            var compilation = CSharpCompilation.Create(
                assemblyName: compilationName,
                syntaxTrees: syntaxTrees,
                references: references, options: options);

            var runtimeReferences = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
                .Select(a => MetadataReference.CreateFromFile(a.Location))
                .Cast<MetadataReference>()
                .ToList();

            compilation = compilation.AddReferences(runtimeReferences);

            var generator = new T();
            GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

            driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out _, out _);

            SettingsTask result = Verifier.Verify(driver);
            result.UseDirectory($"Snapshots/{subDirectory}");

            if (!string.IsNullOrWhiteSpace(customFilename))
            {
                result.UseFileName(customFilename);
            }

            return result.ScrubLines(static x => x.StartsWith("//HintName", StringComparison.InvariantCulture));
        }
    }
}
