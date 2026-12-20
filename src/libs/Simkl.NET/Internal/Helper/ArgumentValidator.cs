using System.Runtime.CompilerServices;

namespace SimklNET
{
    internal static class ArgumentValidator
    {
        /// <summary>
        /// Validates a required value: <see langword="null" /> throws an <see cref="ArgumentNullException" />, an empty value, only
        /// whitespace or (with <paramref name="checkSpaces" />) whitespace in it an <see cref="ArgumentException" />, both with the
        /// message and the name of the argument on all target frameworks.
        /// </summary>
        internal static void ThrowIfNullOrWhiteSpace(string? value, string message, bool checkSpaces = false,
            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        {
            if (value is null)
                throw new ArgumentNullException(paramName, message);

            if (string.IsNullOrWhiteSpace(value) || (checkSpaces && value.ContainsWhiteSpace()))
                throw new ArgumentException(message, paramName);
        }

        /// <summary>
        /// Validates an optional value: null is allowed, but if provided it must not be empty, whitespace or contain whitespace.
        /// </summary>
        internal static void ThrowIfProvidedAndInvalid(string? value, string message, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        {
            if (value != null && (string.IsNullOrWhiteSpace(value) || value.ContainsWhiteSpace()))
                throw new ArgumentException(message, paramName);
        }

        internal static void ThrowIfNull<T>(T? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
#if NETSTANDARD2_0 || NETSTANDARD2_1 || NET5_0
        {
            if (argument is null)
                throw new ArgumentNullException(paramName);
        }
#else
            => ArgumentNullException.ThrowIfNull(argument, paramName);
#endif
    }
}
