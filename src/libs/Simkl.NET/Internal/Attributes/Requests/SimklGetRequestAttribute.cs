using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    ///<summary>Creates a Simkl GET request.</summary>
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklGetRequestAttribute(string path) : SimklRequestAttribute(HttpMethod.Get, path)
    {
    }
}
