using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    ///<summary>Creates a Simkl PUT request.</summary>
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklPutRequestAttribute(string path) : SimklRequestAttribute(HttpMethod.Put, path)
    {
    }
}
