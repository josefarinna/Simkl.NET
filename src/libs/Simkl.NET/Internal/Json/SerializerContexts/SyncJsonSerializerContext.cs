#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklSyncActivities))]
    [JsonSerializable(typeof(SimklSyncAddedListItems))]
    [JsonSerializable(typeof(SimklSyncAddedResponse))]
    [JsonSerializable(typeof(SimklSyncAddToListPost))]
    [JsonSerializable(typeof(SimklSyncAddToListResponse))]
    [JsonSerializable(typeof(SimklSyncAllItems))]
    [JsonSerializable(typeof(SimklSyncCounts))]
    [JsonSerializable(typeof(SimklSyncCustomListActivities))]
    [JsonSerializable(typeof(SimklSyncCustomListsActivities))]
    [JsonSerializable(typeof(SimklSyncDeletedResponse))]
    [JsonSerializable(typeof(SimklSyncEditDatesError))]
    [JsonSerializable(typeof(SimklSyncEditDatesErrorDetails))]
    [JsonSerializable(typeof(SimklSyncEditDatesResponse))]
    [JsonSerializable(typeof(SimklSyncEditMemosError))]
    [JsonSerializable(typeof(SimklSyncEditMemosErrorDetails))]
    [JsonSerializable(typeof(SimklSyncEditMemosResponse))]
    [JsonSerializable(typeof(SimklSyncEpisode))]
    [JsonSerializable(typeof(SimklSyncEpisodeIDs))]
    [JsonSerializable(typeof(SimklSyncHistoryEpisode))]
    [JsonSerializable(typeof(SimklSyncHistoryItem))]
    [JsonSerializable(typeof(SimklSyncHistoryPost))]
    [JsonSerializable(typeof(SimklSyncLibraryEpisode))]
    [JsonSerializable(typeof(SimklSyncLibraryItem))]
    [JsonSerializable(typeof(SimklSyncLibrarySeason))]
    [JsonSerializable(typeof(SimklSyncListItem))]
    [JsonSerializable(typeof(SimklSyncMediaActivities))]
    [JsonSerializable(typeof(SimklSyncMemoItem))]
    [JsonSerializable(typeof(SimklSyncMemosPost))]
    [JsonSerializable(typeof(SimklSyncNextToWatchInfo))]
    [JsonSerializable(typeof(SimklSyncNotFound))]
    [JsonSerializable(typeof(SimklSyncRatingItem))]
    [JsonSerializable(typeof(SimklSyncRatingsPost))]
    [JsonSerializable(typeof(SimklSyncSeason))]
    [JsonSerializable(typeof(SimklSyncSettingsActivities))]
    [JsonSerializable(typeof(SimklSyncStatusItem))]
    [JsonSerializable(typeof(SimklSyncStatusResult))]
    [JsonSerializable(typeof(SimklSyncEpisodeNumber))]
    [JsonSerializable(typeof(SimklSyncTVDBEpisodeNumber))]
    [JsonSerializable(typeof(SimklSyncWatchedEpisode))]
    [JsonSerializable(typeof(SimklSyncWatchedItem))]
    [JsonSerializable(typeof(SimklSyncWatchedLookupItem))]
    [JsonSerializable(typeof(SimklSyncWatchedSeason))]
    [JsonSerializable(typeof(IReadOnlyList<SimklSyncWatchedItem>))]
    [JsonSerializable(typeof(IList<SimklSyncWatchedItem>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklSyncWatchedLookupItem>))]
    [JsonSerializable(typeof(IList<SimklSyncWatchedLookupItem>))]
    internal sealed partial class SyncJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
