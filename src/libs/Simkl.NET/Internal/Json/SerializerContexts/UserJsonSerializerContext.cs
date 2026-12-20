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
    // The reader of optional items also reads arrays (ExecuteOptionalItemRequestAsync), although Simkl answers with an object or null.
    [JsonSerializable(typeof(IReadOnlyList<SimklUserRecentlyWatched>))]
    [JsonSerializable(typeof(SimklUserSettings))]
    [JsonSerializable(typeof(SimklUserShowListStats))]
    [JsonSerializable(typeof(SimklUserShowStats))]
    [JsonSerializable(typeof(SimklUserSpoilerSettings))]
    [JsonSerializable(typeof(SimklUserStats))]
    [JsonSerializable(typeof(SimklUserWeekStats))]
    internal sealed partial class UserJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
