using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    ///<summary>Creates a Simkl DELETE request.</summary>
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklDeleteRequestAttribute(string path) : SimklRequestAttribute(HttpMethod.Delete, path)
    {
    }
}
