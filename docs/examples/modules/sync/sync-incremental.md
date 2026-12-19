# Incremental Sync

In this example we keep a local copy of the library of a Simkl user up to date. The first sync reads the whole library; the next ones only request what changed since the previous sync, as the [Simkl sync guide](https://api.simkl.org/api-reference/sync) recommends.

All methods of the Sync module require OAuth authorization, so the client needs an access token of the user. Read the [authentication examples](../../auth/oauth-authentication.md) to get one.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncIncrementalExample.cs#CreateClient)]

## First Sync

Read the activities together with the whole library, and store them: they are the starting point of the next sync.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncIncrementalExample.cs#FullSync)]

## Compare the Activities

The next syncs start with the activities, which tell when each part of the library last changed. If nothing changed, there is nothing else to request.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncIncrementalExample.cs#CompareActivities)]

## Sync the Changes

Only the types that changed are requested, with the time of their last change as `dateFrom`, so Simkl only returns the items changed after it.

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncIncrementalExample.cs#SyncChanges)]

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncIncrementalExample.cs#SyncChangesMethod)]

> [!NOTE]
> Removed items are not returned with `dateFrom`. When `RemovedFromList` changed, read only the IDs of the whole list (`SimklAllItemsExtendedInfo.SimklIDsOnly`) and remove the local items that are no longer in it.

The complete code of this example:

[!code-csharp[](../../../codesnippets/examples/modules/sync/SyncIncrementalExample.cs)]
