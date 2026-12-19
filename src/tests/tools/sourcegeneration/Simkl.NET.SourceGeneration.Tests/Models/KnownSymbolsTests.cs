using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Models
{
    public sealed class KnownSymbolsTests
    {
        private const string TypeName = "Shared.SharedType";
        private const string PublicType = "namespace Shared { public sealed class SharedType { } }";
        private const string InternalType = "namespace Shared { internal sealed class SharedType { } }";
        private const string PrivateNestedType = "namespace Shared { public sealed class Outer { private sealed class Inner { } } }";

        [Fact]
        public void TestResolvesTypeOfCompilation()
        {
            INamedTypeSymbol? type = Resolve(TypeName, [], PublicType);

            type.ShouldNotBeNull();
            type.ContainingAssembly.Name.ShouldBe("Main");
        }

        [Fact]
        public void TestResolvesTypeOfSingleReference()
            => Resolve(TypeName, [CreateReference("First", PublicType)])!.ContainingAssembly.Name.ShouldBe("First");

        [Fact]
        public void TestResolvesOnlyAccessibleTypeOfReferences()
            => Resolve(TypeName, [CreateReference("First", InternalType), CreateReference("Second", PublicType)])!.ContainingAssembly.Name.ShouldBe("Second");

        [Fact]
        public void TestResolvesInternalTypeOfReferenceWithInternalsVisibleTo()
        {
            const string InternalsVisibleTo = "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"Main\")]";

            INamedTypeSymbol? type = Resolve(TypeName, [CreateReference("First", InternalsVisibleTo + InternalType), CreateReference("Second", InternalType)]);
            type!.ContainingAssembly.Name.ShouldBe("First");
        }

        [Fact]
        public void TestDoesNotResolveAmbiguousTypeOfReferences()
            => Resolve(TypeName, [CreateReference("First", PublicType), CreateReference("Second", PublicType)]).ShouldBeNull();

        [Fact]
        public void TestDoesNotResolveInaccessibleTypesOfReferences()
        {
            Resolve(TypeName, [CreateReference("First", InternalType), CreateReference("Second", InternalType)]).ShouldBeNull();
            Resolve("Shared.Outer+Inner", [CreateReference("First", PrivateNestedType), CreateReference("Second", PrivateNestedType)]).ShouldBeNull();
        }

        [Fact]
        public void TestDoesNotResolveUnknownType()
            => Resolve("Shared.UnknownType", [CreateReference("First", PublicType)]).ShouldBeNull();

        [Fact]
        public void TestCachesResolvedType()
        {
            var knownSymbols = new TestKnownSymbols(CreateCompilation([], PublicType));

            INamedTypeSymbol? first = knownSymbols.Resolve(TypeName);
            knownSymbols.Resolve(TypeName).ShouldBeSameAs(first);
            knownSymbols.SystemFlagsAttributeType.ShouldNotBeNull();
        }

        private static INamedTypeSymbol? Resolve(string typeName, MetadataReference[] references, string source = "")
            => new TestKnownSymbols(CreateCompilation(references, source)).Resolve(typeName);

        private static CSharpCompilation CreateCompilation(MetadataReference[] references, string source)
            => CSharpCompilation.Create("Main", [CSharpSyntaxTree.ParseText(source)],
                [MetadataReference.CreateFromFile(typeof(object).Assembly.Location), .. references],
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        private static CompilationReference CreateReference(string assemblyName, string source)
            => CSharpCompilation.Create(assemblyName, [CSharpSyntaxTree.ParseText(source)],
                [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)).ToMetadataReference();

        private sealed class TestKnownSymbols(Compilation compilation) : KnownSymbols(compilation)
        {
            private OptionalValue<INamedTypeSymbol?> _type;

            internal INamedTypeSymbol? Resolve(string fullQualifiedName) => GetOrResolveType(fullQualifiedName, ref _type);
        }
    }
}
