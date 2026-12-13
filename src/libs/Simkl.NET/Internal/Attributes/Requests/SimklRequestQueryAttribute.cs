using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklRequestQueryAttribute(string? queryName = null) : Attribute
    {
        public string? QueryName { get; } = queryName;

        public bool UseCacheEfficientDateTime { get; set; }
    }
}
