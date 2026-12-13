# Sync Library

In this example we read the library of a Simkl user: when it last changed, the shows the user is watching and the paused playback sessions.

All methods of the Sync module require OAuth authorization, so the client needs an access token of the user. Read the [authentication examples](../../auth/oauth-authentication.md) to get one.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncLibraryExample.cs#CreateClient)]

## Get Activities

The activities tell when each part of the user's library last changed. Compare them with the previous sync to only request what changed.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncLibraryExample.cs#GetActivities)]

## Get Watching Shows

The shows of the "watching" list, with their progress and the next episode to watch.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncLibraryExample.cs#GetWatchingShows)]

## Get Paused Playback Sessions

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncLibraryExample.cs#GetPlayback)]

The complete code of this example:

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncLibraryExample.cs)]
