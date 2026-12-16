#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklUserAccount))]
    [JsonSerializable(typeof(SimklUserDashboardSettings))]
    [JsonSerializable(typeof(SimklUserDefaultWatchedDates))]
    [JsonSerializable(typeof(SimklUserMovieListStats))]
    [JsonSerializable(typeof(SimklUserMovieStats))]
    [JsonSerializable(typeof(SimklUserMyListSettings))]
    [JsonSerializable(typeof(SimklUserPreferences))]
    [JsonSerializable(typeof(SimklUserProfile))]
    [JsonSerializable(typeof(SimklUserRecentlyWatched))]
    [JsonSerializable(typeof(SimklUserSettings))]
    [JsonSerializable(typeof(SimklUserShowListStats))]
    [JsonSerializable(typeof(SimklUserShowStats))]
    [JsonSerializable(typeof(SimklUserSpoilerSettings))]
    [JsonSerializable(typeof(SimklUserStats))]
    [JsonSerializable(typeof(SimklUserWeekStats))]
    public sealed partial class UserJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
