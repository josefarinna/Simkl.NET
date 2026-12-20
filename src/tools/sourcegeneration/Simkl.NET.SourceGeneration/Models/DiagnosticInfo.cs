using Microsoft.CodeAnalysis;
using SimklNET.SourceGeneration.Common;

namespace SimklNET.SourceGeneration.Models
{
    /// <summary>A diagnostic, which is equal by value, so that it can be cached by the incremental generator.</summary>
    public readonly struct DiagnosticInfo : IEquatable<DiagnosticInfo>
    {
        public DiagnosticDescriptor? Descriptor { get; private init; }

        public LocationInfo? Location { get; private init; }

        public static DiagnosticInfo Create(DiagnosticDescriptor descriptor, Location? location)
            => new()
            {
                Descriptor = descriptor,
                Location = LocationInfo.From(location)
            };

        public Diagnostic CreateDiagnostic()
            => Diagnostic.Create(Descriptor ?? throw new InvalidOperationException("The diagnostic has no descriptor."), Location?.ToLocation());

        public override bool Equals(object obj) => obj is DiagnosticInfo diagnosticInfo && Equals(diagnosticInfo);

        // A default instance has no descriptor.
        public bool Equals(DiagnosticInfo other)
            => EqualityComparer<DiagnosticDescriptor?>.Default.Equals(Descriptor, other.Descriptor) && Location == other.Location;

        public override int GetHashCode() => HashHelpers.Combine(Descriptor?.GetHashCode() ?? 0, Location?.GetHashCode() ?? 0);

        public static bool operator ==(DiagnosticInfo left, DiagnosticInfo right) => left.Equals(right);

        public static bool operator !=(DiagnosticInfo left, DiagnosticInfo right) => !(left == right);
    }
}