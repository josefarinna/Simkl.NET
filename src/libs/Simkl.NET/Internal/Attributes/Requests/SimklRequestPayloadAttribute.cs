using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklRequestPayloadAttribute() : Attribute
    {
    }
}
