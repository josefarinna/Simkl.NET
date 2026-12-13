using SimklNET.SourceGeneration.Common;

namespace SimklNET.SourceGeneration.Enums
{
    internal static class EnumConstants
    {
        internal const string SimklEnumAttributeName = "SimklEnumAttribute";

        internal const string SimklEnumMemberAttributeName = "SimklEnumMemberAttribute";

        internal const string FullSimklEnumAttributeName = Constants.LibraryNamespace + "." + SimklEnumAttributeName;

        internal const string FullSimklEnumMemberAttributeName = Constants.LibraryNamespace + "." + SimklEnumMemberAttributeName;

        internal const string SimklEnumPropertyJsonSeparator = "JsonSeparator";

        internal const string SimklEnumPropertyQueryName = "QueryName";

        internal const string SimklEnumPropertyHasPathSupport = "HasPathSupport";

        internal const string SimklEnumPropertyHasQuerySupport = "HasQuerySupport";

        internal const string SimklEnumPropertySupportNumberDeserialization = "SupportNumberDeserialization";

        internal const string SimklEnumMemberPropertyJsonValue = "JsonValue";

        internal const string SimklEnumMemberPropertyUriValue = "UriValue";

        internal const string SimklEnumMemberPropertyDisplayName = "DisplayName";

        internal static class TrackingNames
        {
            internal const string InitialEnumExtraction = "InitialEnumExtraction";

            internal const string FilteredEnums = "FilteredEnums";

            internal const string InitialParameterEnumExtraction = "InitialParameterEnumExtraction";

            internal const string FilteredParameterEnums = "FilteredParameterEnums";
        }
    }
}
