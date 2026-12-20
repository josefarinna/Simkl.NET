using System.Runtime.CompilerServices;

namespace SimklNET
{
    internal static class ArgumentValidator
    {
        internal static void ThrowIfNullOrWhiteSpace(string? value, string message, bool checkSpaces = false)
        {
#if NET8_0_OR_GREATER
            ArgumentException.ThrowIfNullOrWhiteSpace(value);

            if (checkSpaces && value.ContainsWhiteSpace())
                throw new ArgumentException(message, nameof(value));
#else
            if (string.IsNullOrWhiteSpace(value) || (checkSpaces && value!.ContainsWhiteSpace()))
                throw new ArgumentException(message, nameof(value));
#endif
        }

        /// <summary>
        /// Validates an optional value: null is allowed, but if provided it must not be empty, whitespace or contain whitespace.
        /// </summary>
        internal static void ThrowIfProvidedAndInvalid(string? value, string message)
        {
            if (value != null && (string.IsNullOrWhiteSpace(value) || value.ContainsWhiteSpace()))
                throw new ArgumentException(message, nameof(value));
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
