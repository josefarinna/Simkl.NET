using System.Net;
using System.Text.Json;

namespace SimklNET
{
    internal static class Constants
    {
        internal static class Api
        {
            internal const string BaseURL = "https://api.simkl.com/";

            /// <summary>The CDN with the static, public data files (trending and calendar).</summary>
            internal const string BaseDataURL = "https://data.simkl.in/";

            internal const string BaseAuthorizationURL = "https://simkl.com/";

            internal const string RedirectUri = "urn:ietf:wg:oauth:2.0:oob";

            internal const string AppName = "simkl-net";

            /// <summary>The NuGet package version of the library, computed by Nerdbank.GitVersioning from version.json.</summary>
            internal const string AppVersion = ThisAssembly.NuGetPackageVersion;
        }

        internal static class Request
        {
            internal const string UserAgent = "Simkl.NET/" + Api.AppVersion;

            internal static class QueryParameters
            {
                internal const string ClientID = "client_id";

                internal const string AppName = "app-name";

                internal const string AppVersion = "app-version";
            }
        }

        internal static class OAuthErrors
        {
            internal const string AuthorizationPending = "authorization_pending";

            internal const string SlowDown = "slow_down";

            internal const string ExpiredToken = "expired_token";

            internal const string InvalidClient = "invalid_client";

            internal const string InvalidGrant = "invalid_grant";

            internal const uint SlowDownIntervalIncreaseInSeconds = 5;
        }

        internal static class ScrobbleErrors
        {
            /// <summary>The error of a canceled item, which has no check-in and no running or paused playback.</summary>
            internal const string Empty = "empty";
        }

        internal static class StatusCodes
        {
            internal const HttpStatusCode Success = HttpStatusCode.OK;

            internal const HttpStatusCode SuccessResourceCreated = HttpStatusCode.Created;

            internal const HttpStatusCode SuccessNoContent = HttpStatusCode.NoContent;

            internal const HttpStatusCode BadRequest = HttpStatusCode.BadRequest;

            internal const HttpStatusCode Unauthorized = HttpStatusCode.Unauthorized;

            internal const HttpStatusCode Forbidden = HttpStatusCode.Forbidden;

            internal const HttpStatusCode NotFound = HttpStatusCode.NotFound;

            internal const HttpStatusCode MethodNotAllowed = HttpStatusCode.MethodNotAllowed;

            internal const HttpStatusCode Conflict = HttpStatusCode.Conflict;

            internal const HttpStatusCode ClientIDFailed = HttpStatusCode.PreconditionFailed;

#if NETSTANDARD2_0
            internal const HttpStatusCode RateLimitExceeded = (HttpStatusCode)429;
#else
            internal const HttpStatusCode RateLimitExceeded = HttpStatusCode.TooManyRequests;
#endif

            internal const HttpStatusCode ServerError = HttpStatusCode.InternalServerError;

            internal const HttpStatusCode ServiceUnavailableBadGateway = HttpStatusCode.BadGateway;

            internal const HttpStatusCode ServiceUnavailable = HttpStatusCode.ServiceUnavailable;

            internal const HttpStatusCode ServiceUnavailableGatewayTimeout = HttpStatusCode.GatewayTimeout;

            internal const HttpStatusCode ServiceUnavailableCloudflareError520 = (HttpStatusCode)520;

            internal const HttpStatusCode ServiceUnavailableCloudflareError521 = (HttpStatusCode)521;

            internal const HttpStatusCode ServiceUnavailableCloudflareError522 = (HttpStatusCode)522;
        }

#if NETSTANDARD2_0
        internal static class MediaTypeNames
        {
            internal const string ApplicationJson = "application/json";
        }
#endif

        internal static class Json
        {
#if NET8_0_OR_GREATER
            internal static readonly JsonNamingPolicy NamingPolicy = JsonNamingPolicy.SnakeCaseLower;
#else
            internal static readonly JsonNamingPolicy NamingPolicy = new LowerSnakeCaseJsonNamingPolicy();
#endif

            internal static readonly JsonSerializerOptions JsonOptions = new()
            {
                PropertyNamingPolicy = NamingPolicy,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                Converters =
                {
                    new SimklAccessScopeJsonConverter(),
                    new SimklAccessTokenGrantTypeJsonConverter(),
                    new SimklAccessTokenTypeJsonConverter(),
                    new SimklAccountTypeJsonConverter(),
                    new SimklAnimeTitleLanguageJsonConverter(),
                    new SimklAnimeTypeJsonConverter(),
                    new SimklCustomListMediaTypeJsonConverter(),
                    new SimklCustomListAccessRightJsonConverter(),
                    new SimklCustomListPrivacyJsonConverter(),
                    new SimklCustomListRoleJsonConverter(),
                    new SimklCustomListTypeJsonConverter(),
                    new SimklDefaultWatchedDateJsonConverter(),
                    new SimklEditDatesErrorCodeJsonConverter(),
                    new SimklEditMemosErrorCodeJsonConverter(),
                    new SimklEpisodeTypeJsonConverter(),
                    new SimklFinaleTypeJsonConverter(),
                    new SimklItemTypeJsonConverter(),
                    new SimklMediaTypeJsonConverter(),
                    new SimklMyListSortOrderJsonConverter(),
                    new SimklPlaybackItemTypeJsonConverter(),
                    new SimklReleaseTypeJsonConverter(),
                    new SimklRewatchStatusJsonConverter(),
                    new SimklScrobbleActionJsonConverter(),
                    new SimklSearchFileTypeJsonConverter(),
                    new SimklTokenTypeHintJsonConverter(),
                    new SimklTrailerTypeJsonConverter(),
                    new SimklWatchlistStatusJsonConverter()
                }
            };
        }

        internal static class ResponseHeaders
        {
            internal const string HEADER_PAGINATION_PAGE_KEY = "X-Pagination-Page";

            internal const string HEADER_PAGINATION_LIMIT_KEY = "X-Pagination-Limit";

            internal const string HEADER_PAGINATION_PAGE_COUNT_KEY = "X-Pagination-Page-Count";

            internal const string HEADER_PAGINATION_ITEM_COUNT_KEY = "X-Pagination-Item-Count";

            internal const string HEADER_RATE_LIMIT_LIMIT = "X-RateLimit-Limit";

            internal const string HEADER_RATE_LIMIT_REMAINING = "X-RateLimit-Remaining";

            internal const string HEADER_RETRY_AFTER = "Retry-After";
        }
    }
}
