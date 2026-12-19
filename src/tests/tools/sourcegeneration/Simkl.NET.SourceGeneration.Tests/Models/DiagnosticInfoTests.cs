using Microsoft.CodeAnalysis;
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
        private static readonly Location s_location = Location.Create("file.cs", new TextSpan(1, 2), new LinePositionSpan(new LinePosition(0, 1), new LinePosition(0, 3)));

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
            diagnostic.Location.ShouldBe(s_location);
        }
    }
}
