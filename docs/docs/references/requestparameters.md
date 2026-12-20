# Request Parameters

Many methods of the [modules](modules.md) accept optional parameters to filter the results or to get more information. All of them are optional: a parameter that is not set is not sent.

## Item Type and List Status

[`SimklItemType`](xref:SimklNET.SimklItemType) selects the kind of items (`Movie`, `Show` or `Anime`), and [`SimklWatchlistStatus`](xref:SimklNET.SimklWatchlistStatus) the list of the user's library (`Watching`, `PlanToWatch`, `Completed`, `Hold`, `Dropped`, etc.).

```csharp
using SimklNET;

// The anime the user plans to watch
SimklResponse<SimklSyncAllItems> response = await client.Sync.GetAllItemsAsync(SimklItemType.Anime, SimklWatchlistStatus.PlanToWatch);
```

> [!NOTE]
> A status can only be used together with a type. Otherwise, an `ArgumentException` is thrown.

## Date Filters

`dateFrom` only returns the items that changed after the given time. Use it together with [`GetActivitiesAsync`](xref:SimklNET.SimklSyncModule.GetActivitiesAsync(System.Threading.CancellationToken)) to only sync what changed since the last sync:

```csharp
using SimklNET;

// Pass the matching timestamp of the activities returned by the previous sync
SimklResponse<SimklSyncAllItems> changedItems = await client.Sync.GetAllItemsAsync(dateFrom: lastActivity);
```

## Extended Info

[`SimklAllItemsExtendedInfo`](xref:SimklNET.SimklAllItemsExtendedInfo) is a `[Flags]` enumeration that selects how much information [`GetAllItemsAsync`](xref:SimklNET.SimklSyncModule) returns. Simkl never rejects a combination: `SimklIDsOnly` takes precedence over all other values, and `IDsOnly` over the full values. Combine `FullAnimeSeasons` and `FullSeasonsTMDB` for both the TVDB and the TMDB numbers of the anime episodes:

| Value | Description |
|------|-------------|
| `Full` | Full information for each item. |
| `FullAnimeSeasons` | Full information for each item, with anime seasons. |
| `FullSeasonsTMDB` | Full information for each item, with the TMDB season and episode numbers of each episode, and the `ExternalIDs` of each show: the numbers of an episode belong to the TMDB show of `ExternalIDs.TMDB` that holds it, or else to the main TMDB show. |
| `SimklIDsOnly` | Only the Simkl IDs of each item. |
| `IDsOnly` | Only the IDs of each item. |

[`SimklWatchedExtendedInfo`](xref:SimklNET.SimklWatchedExtendedInfo) is a `[Flags]` enumeration for [`GetWatchedAsync`](xref:SimklNET.SimklSyncModule). You can combine its values with the bitwise OR operator:

```csharp
using SimklNET;

var items = new List<SimklSyncWatchedLookupItem>
{
    new() { IDs = new SimklIDs { IMDB = "tt0903747" } },
    new() { Title = "Inception", Year = 2010 }
};

SimklWatchedExtendedInfo extendedInfo = SimklWatchedExtendedInfo.Counters | SimklWatchedExtendedInfo.Episodes;
SimklListResponse<SimklSyncWatchedItem> watched = await client.Sync.GetWatchedAsync(items, extendedInfo);
```

| Flag | Description |
|------|-------------|
| `Counters` | Episode counters. |
| `Episodes` | The watched status of each episode. |
| `Specials` | Include specials. |

## Library Item Options

[`GetAllItemsAsync`](xref:SimklNET.SimklSyncModule) has further options, which add information to every item:

| Parameter | Description |
|---|---|
| `allowRewatch` | Whether rewatch sessions are returned as separate entries. |
| `includeNextWatchInfo` | Information about the next episode to watch. |
| `includeEpisodeWatchedAt` | The watch date of each episode. |
| `includeEpisodeTVDBIDs` | The TVDB ID of each episode. |
| `includeEpisodeRuntime` | The runtime of each episode. |
| `includeAllEpisodes` | Which episodes are returned for completed items ([`SimklIncludeAllEpisodes`](xref:SimklNET.SimklIncludeAllEpisodes)): all, only those of the original watch, or none. |
| `includeMemos` | The user's memos. |
| `useEnglishTitles` | English titles, instead of the titles in the user's profile language. |
| `onlyAnimeMovies` | Only anime movies are returned for anime. |

## Post Objects

Methods that change the user's library take a post object, e.g. [`SimklSyncHistoryPost`](xref:SimklNET.SimklSyncHistoryPost), [`SimklSyncAddToListPost`](xref:SimklNET.SimklSyncAddToListPost), [`SimklSyncRatingsPost`](xref:SimklNET.SimklSyncRatingsPost) or [`SimklSyncMemosPost`](xref:SimklNET.SimklSyncMemosPost). Items can be identified by any of their [`SimklIDs`](xref:SimklNET.SimklIDs), or by title and year.

```csharp
using SimklNET;

var historyPost = new SimklSyncHistoryPost
{
    Movies =
    [
        new SimklSyncHistoryItem
        {
            IDs = new SimklIDs { IMDB = "tt1375666" },
            WatchedAt = DateTime.UtcNow
        }
    ],
    Shows =
    [
        new SimklSyncHistoryItem
        {
            Title = "Breaking Bad",
            Year = 2008,
            Seasons = [new SimklSyncSeason { Number = 1, Episodes = [new SimklSyncEpisode { Number = 1 }] }]
        }
    ]
};

SimklResponse<SimklSyncAddedResponse> response = await client.Sync.AddToHistoryAsync(historyPost);
```

A post object is validated before it is sent. If it is empty or contains invalid data, a [`SimklPostValidationException`](xref:SimklNET.SimklPostValidationException) is thrown.
