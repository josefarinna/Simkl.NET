using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklRequestParameterAttribute() : Attribute
    {
        public bool UseCacheEfficientDateTime { get; set; }
    }
}
