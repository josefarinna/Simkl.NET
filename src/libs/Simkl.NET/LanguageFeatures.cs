using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

// Polyfills of types, which the compiler needs and older target frameworks don't have. They are internal: public types in
// System.* would conflict (CS0433) with those of .NET in the projects that reference this assembly.

#if SIMKL_NETSTANDARD_TARGET
namespace System.Runtime.CompilerServices
{
    // Fix for error "CS0518 Predefined type 'System.Runtime.CompilerServices.IsExternalInit' is not defined or imported"
    [EditorBrowsable(EditorBrowsableState.Never)]
    [ExcludeFromCodeCoverage]
    internal sealed class IsExternalInit { }

    // Fix for the name of the argument in ArgumentValidator, which .NET Core 3.0 and later have.
    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [ExcludeFromCodeCoverage]
#pragma warning disable CS9113 // Parameter is unread.
    internal sealed class CallerArgumentExpressionAttribute(string parameterName) : Attribute { }
#pragma warning restore CS9113 // Parameter is unread.
}
#endif

#if SIMKL_NETSTANDARD_TARGET || NET5_0 || NET6_0
namespace System.Runtime.CompilerServices
{
    // Fix for error "CS0656 Missing compiler required member 'System.Runtime.CompilerServices.RequiredMemberAttribute..ctor'"
    [AttributeUsage(AttributeTargets.All)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [ExcludeFromCodeCoverage]
    internal sealed class RequiredMemberAttribute : Attribute { }

    // Fix for error "CS0656 Missing compiler required member 'System.Runtime.CompilerServices.CompilerFeatureRequiredAttribute..ctor'"
    [AttributeUsage(AttributeTargets.All)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [ExcludeFromCodeCoverage]
#pragma warning disable CS9113 // Parameter is unread.
    internal sealed class CompilerFeatureRequiredAttribute(string name) : Attribute { }
#pragma warning restore CS9113 // Parameter is unread.
}

namespace System.Diagnostics.CodeAnalysis
{
    // Fix for error "CS0656 Missing compiler required member 'System.Diagnostics.CodeAnalysis.SetsRequiredMemberAttribute..ctor'"
    [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [ExcludeFromCodeCoverage]
    internal sealed class SetsRequiredMembersAttribute : Attribute { }
}
#endif
