using SimklNET.SourceGeneration.Common;

namespace SimklNET.SourceGeneration.Requests
{
    internal static class RequestConstants
    {
        internal const string SimklOAuthRequirementName = "SimklOAuthRequirement";

        internal const string SimklRequestAttributeName = "SimklRequestAttribute";

        internal const string SimklGetRequestAttributeName = "SimklGetRequestAttribute";

        internal const string SimklPostRequestAttributeName = "SimklPostRequestAttribute";

        internal const string SimklPutRequestAttributeName = "SimklPutRequestAttribute";

        internal const string SimklDeleteRequestAttributeName = "SimklDeleteRequestAttribute";

        internal const string SimklExtendedInfoName = "SimklExtendedInfo";

        internal const string SimklRequestParameterAttributeName = "SimklRequestParameterAttribute";

        internal const string SimklRequestQueryAttributeName = "SimklRequestQueryAttribute";

        internal const string SimklRequestPayloadAttributeName = "SimklRequestPayloadAttribute";

        internal const string FullSimklExtendedInfoName = Constants.LibraryNamespace + "." + SimklExtendedInfoName;

        internal const string FullSimklOAuthRequirementName = Constants.LibraryNamespace + "." + SimklOAuthRequirementName;

        internal const string FullSimklRequestAttributeName = Constants.LibraryNamespace + "." + SimklRequestAttributeName;

        internal const string FullSimklGetRequestAttributeName = Constants.LibraryNamespace + "." + SimklGetRequestAttributeName;

        internal const string FullSimklPostRequestAttributeName = Constants.LibraryNamespace + "." + SimklPostRequestAttributeName;

        internal const string FullSimklPutRequestAttributeName = Constants.LibraryNamespace + "." + SimklPutRequestAttributeName;

        internal const string FullSimklDeleteRequestAttributeName = Constants.LibraryNamespace + "." + SimklDeleteRequestAttributeName;

        internal const string FullSimklRequestParameterAttributeName = Constants.LibraryNamespace + "." + SimklRequestParameterAttributeName;

        internal const string FullSimklRequestQueryAttributeName = Constants.LibraryNamespace + "." + SimklRequestQueryAttributeName;

        internal const string FullSimklRequestPayloadAttributeName = Constants.LibraryNamespace + "." + SimklRequestPayloadAttributeName;

        internal const string SimklRequestPropertySupportsExtendedInfoName = "SupportsExtendedInfo";

        internal const string SimklRequestPropertySupportsPaginationName = "SupportsPagination";

        internal const string SimklRequestPropertyOAuthRequirementName = "OAuthRequirement";

        internal const string SimklRequestParameterOrQueryUseCacheEfficientDateTimeName = "UseCacheEfficientDateTime";

        internal static class TrackingNames
        {
            internal const string InitialGetRequestsExtraction = "InitialGetRequestsExtraction";

            internal const string FilteredGetRequests = "FilteredGetRequests";

            internal const string InitialPostRequestsExtraction = "InitialPostRequestsExtraction";

            internal const string FilteredPostRequests = "FilteredPostRequests";

            internal const string InitialPutRequestsExtraction = "InitialPutRequestsExtraction";

            internal const string FilteredPutRequests = "FilteredPutRequests";

            internal const string InitialDeleteRequestsExtraction = "InitialDeleteRequestsExtraction";

            internal const string FilteredDeleteRequests = "FilteredDeleteRequests";
        }
    }
}
