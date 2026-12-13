using System.Diagnostics.CodeAnalysis;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    internal abstract class SimklRequestAttribute(HttpMethod method, string path) : Attribute
    {
        public HttpMethod Method { get; } = method;

        public string Path { get; } = path;

        public bool SupportsExtendedInfo { get; set; }

        public bool SupportsPagination { get; set; }

        public SimklOAuthRequirement OAuthRequirement { get; set; }
    }
}
