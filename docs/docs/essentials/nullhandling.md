# Null Handling

The Simkl API does not always return all data. Most properties are only set when the API returns them, for example depending on the extended info or the parameters of a request. Therefore, you should check object properties for null.

```csharp
using SimklNET;

SimklResponse<SimklSyncAllItems> response = await client.Sync.GetAllItemsAsync(SimklItemType.Show);
SimklSyncLibraryItem? show = response.Content?.Shows?.FirstOrDefault();

// null, unless the request includes the memos
string? memo = show?.Memo?.Text;

// with memos

response = await client.Sync.GetAllItemsAsync(SimklItemType.Show, includeMemos: true);
show = response.Content?.Shows?.FirstOrDefault();

// contains the memo text, if the user wrote one
memo = show?.Memo?.Text;
```

The lists of a response are also null if the API does not return them. For example, [`SimklSyncAllItems.Movies`](xref:SimklNET.SimklSyncAllItems.Movies) is null if the user's library has no movies or if only shows were requested.
