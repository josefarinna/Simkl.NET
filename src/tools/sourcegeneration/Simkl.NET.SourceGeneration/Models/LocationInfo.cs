using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace SimklNET.SourceGeneration.Models
{
    /// <summary>
    /// The position of a diagnostic in a source file. Unlike <see cref="Location" />, it doesn't reference the syntax tree, so it
    /// doesn't keep the compilation alive in the cache of the incremental generator, and it is equal by value.
    /// </summary>
    public readonly record struct LocationInfo(string FilePath, TextSpan TextSpan, LinePositionSpan LineSpan)
    {
        public Location ToLocation() => Location.Create(FilePath, TextSpan, LineSpan);

        /// <summary>Gets the position of <paramref name="location" />, or <see langword="null" />, if it is not in a source file.</summary>
        public static LocationInfo? From(Location? location)
            => location is { IsInSource: true, SourceTree: { } sourceTree }
                ? new LocationInfo(sourceTree.FilePath, location.SourceSpan, location.GetLineSpan().Span)
                : null;
    }
}