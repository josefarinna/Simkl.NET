using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Models
{
    public sealed class DiagnosticInfoTests
    {
        // Test descriptors, which are not rules of an analyzer release.
#pragma warning disable RS2008
        private static readonly DiagnosticDescriptor s_descriptor = new("TEST001", "Title", "Message", "Category", DiagnosticSeverity.Error, true);
        private static readonly DiagnosticDescriptor s_otherDescriptor = new("TEST002", "Title", "Message", "Category", DiagnosticSeverity.Error, true);
#pragma warning restore RS2008

        private static readonly SyntaxTree s_syntaxTree = CSharpSyntaxTree.ParseText("class A\n{\n    int B;\n}", path: "file.cs");

        // "B" in line 3.
        private static readonly Location s_location = Location.Create(s_syntaxTree, new TextSpan(18, 1));

        [Fact]
        public void TestEquality()
        {
            var diagnosticInfo = DiagnosticInfo.Create(s_descriptor, s_location);
            var sameDiagnosticInfo = DiagnosticInfo.Create(s_descriptor, s_location);
            var otherDiagnosticInfo = DiagnosticInfo.Create(s_otherDescriptor, s_location);

            diagnosticInfo.Equals(sameDiagnosticInfo).ShouldBeTrue();
            diagnosticInfo.Equals((object)sameDiagnosticInfo).ShouldBeTrue();
            diagnosticInfo.Equals((object)"other").ShouldBeFalse();
            (diagnosticInfo == sameDiagnosticInfo).ShouldBeTrue();
            (diagnosticInfo != otherDiagnosticInfo).ShouldBeTrue();
            diagnosticInfo.Equals(DiagnosticInfo.Create(s_descriptor, null)).ShouldBeFalse();
        }

        // The same position in another parse of the same text is equal: the location doesn't depend on the syntax tree.
        [Fact]
        public void TestEqualityOfLocationsInOtherSyntaxTrees()
        {
            SyntaxTree otherSyntaxTree = CSharpSyntaxTree.ParseText(s_syntaxTree.GetText(TestContext.Current.CancellationToken), path: "file.cs",
                cancellationToken: TestContext.Current.CancellationToken);

            DiagnosticInfo.Create(s_descriptor, Location.Create(otherSyntaxTree, new TextSpan(18, 1)))
                .ShouldBe(DiagnosticInfo.Create(s_descriptor, s_location));
        }

        [Fact]
        public void TestEqualityOfDefaultValues()
        {
            default(DiagnosticInfo).Equals(default).ShouldBeTrue();
            default(DiagnosticInfo).Equals(DiagnosticInfo.Create(s_descriptor, s_location)).ShouldBeFalse();
            DiagnosticInfo.Create(s_descriptor, s_location).Equals(default).ShouldBeFalse();
            default(DiagnosticInfo).GetHashCode().ShouldBe(default(DiagnosticInfo).GetHashCode());
            Should.Throw<InvalidOperationException>(() => default(DiagnosticInfo).CreateDiagnostic());
        }

        [Fact]
        public void TestGetHashCode()
        {
            DiagnosticInfo.Create(s_descriptor, s_location).GetHashCode().ShouldBe(DiagnosticInfo.Create(s_descriptor, s_location).GetHashCode());
            DiagnosticInfo.Create(s_descriptor, null).GetHashCode().ShouldBe(DiagnosticInfo.Create(s_descriptor, null).GetHashCode());
        }

        [Fact]
        public void TestCreateDiagnostic()
        {
            Diagnostic diagnostic = DiagnosticInfo.Create(s_descriptor, s_location).CreateDiagnostic();

            diagnostic.Id.ShouldBe("TEST001");
            diagnostic.Location.SourceSpan.ShouldBe(new TextSpan(18, 1));
            diagnostic.Location.GetLineSpan().Path.ShouldBe("file.cs");
            diagnostic.Location.GetLineSpan().Span.ShouldBe(new LinePositionSpan(new LinePosition(2, 8), new LinePosition(2, 9)));
        }

        [Fact]
        public void TestCreateDiagnosticWithoutSourceLocation()
        {
            Location externalLocation = Location.Create("file.cs", new TextSpan(1, 2), new LinePositionSpan(new LinePosition(0, 1), new LinePosition(0, 3)));

            DiagnosticInfo.Create(s_descriptor, externalLocation).Location.ShouldBeNull();
            DiagnosticInfo.Create(s_descriptor, Location.None).CreateDiagnostic().Location.ShouldBe(Location.None);
        }
    }
}