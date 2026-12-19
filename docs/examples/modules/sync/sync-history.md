# Watch History and Ratings

In this example we mark a movie as watched and rate it, read the user's ratings, and then remove both again.

> [!WARNING]
> This example changes the library of the user. Use a movie that is not in the library yet, because the example removes it from the history at the end.

The client needs an access token of the user, as in the [Sync Library](sync-library.md) example.

## Mark as Watched

Items are identified by their IDs. Pass as many as you have: Simkl resolves them to its own record. `WatchedAt` is the time of the watch; without it, Simkl uses the current time.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncHistoryExample.cs#AddToHistory)]

Items, which Simkl does not find, are not an error: the response lists them in `NotFound`.

## Rate

Ratings go from 1 to 10.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncHistoryExample.cs#AddRating)]

## Get the Ratings

The ratings can be filtered by type and by rating.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncHistoryExample.cs#GetRatings)]

## Remove the Rating and the Watch

The same posts remove the rating and the watch.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncHistoryExample.cs#RemoveRatingAndHistory)]

The complete code of this example:

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncHistoryExample.cs)]
