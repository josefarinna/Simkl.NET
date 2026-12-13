using System.Globalization;

namespace SimklNET
{
    internal static class FloatExtensions
    {
        internal static string ToInvariantCultureString(this float value) => value.ToString(CultureInfo.InvariantCulture);
    }
}
