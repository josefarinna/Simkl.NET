using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SimklNET.SourceGeneration.Requests
{
    public sealed class SimklRequestParserTests
    {
        // The generators only parse classes with a request attribute.
        [Fact]
        public void TestParseClassWithoutRequestAttribute()
        {
            Compilation compilation = TestHelper.CreateCompilation("SourceGeneration.ParserWithoutRequestAttribute", "[System.Obsolete] public sealed partial class TestRequest { }");
            SyntaxTree syntaxTree = compilation.SyntaxTrees.First();

            ClassDeclarationSyntax classDeclaration = syntaxTree.GetRoot(TestContext.Current.CancellationToken)
                .DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

            var parser = new SimklRequestParser(new KnownRequestSymbols(compilation));

            parser.Parse(classDeclaration, compilation.GetSemanticModel(syntaxTree), TestContext.Current.CancellationToken).ShouldBeNull();
            parser.Diagnostics.ShouldBeEmpty();
        }
    }
}