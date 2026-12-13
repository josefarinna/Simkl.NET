using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    ///<summary>Creates a Simkl POST request.</summary>
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    internal sealed class SimklPostRequestAttribute(string path) : SimklRequestAttribute(HttpMethod.Post, path)
    {
    }
}
