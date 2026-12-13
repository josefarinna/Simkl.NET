# Modules

The modules of the library represent the sections of the official [Simkl API documentation](https://api.simkl.org/). You do not create an instance of a module directly. Access each module through a [`SimklClient`](xref:SimklNET.SimklClient) instance.

## Auth

This module contains all methods of the Simkl API [AUTH V2](https://api.simkl.org/api-reference/auth-v2) section. Read [Authentication and Authorization](../essentials/auth.md) for how to use them.

Access this module via [`SimklClient.Auth`](xref:SimklNET.SimklClient.Auth).

| Method | Description |
|---|---|
| `CreateAuthorizationUrl` | Creates the URL of the authorization code flow with PKCE |
| `CreateAuthorizationUrlWithDefaultState` | Creates the URL of the authorization code flow, with the client's anti-forgery token as state |
| `GetAuthorizationAsync` | Exchanges the authorization code for an authorization |
| `GenerateDeviceAsync` | Starts the device flow |
| `PollForAuthorizationAsync` | Polls for the authorization of a device |
| `RefreshAuthorizationAsync` | Refreshes an authorization |
| `RevokeAuthorizationAsync` | Revokes an access token or refresh token |

## Sync

This module contains all methods of the Simkl API [Sync](https://api.simkl.org/api-reference/sync) section. All of them require OAuth authorization.

Access this module via [`SimklClient.Sync`](xref:SimklNET.SimklClient.Sync).

| Method | Description |
|---|---|
| `GetActivitiesAsync` | Gets the time of the last change of each part of the user's library. Use it to only sync what changed. |
| `GetAllItemsAsync` | Gets the shows, anime and movies of the user's library, optionally filtered by type, status and date |
| `AddToListAsync` | Moves items to a list (watching, plan to watch, completed, etc.) |
| `AddToHistoryAsync` | Marks movies, shows, seasons and episodes as watched |
| `RemoveFromHistoryAsync` | Removes items from the watch history |
| `EditHistoryDatesAsync` | Changes the watch dates of items in the history |
| `EditHistoryMemosAsync` | Sets or clears the memos of items |
| `GetRatingsAsync` | Gets the rated items, optionally filtered by type, ratings and date |
| `AddRatingsAsync` | Adds or updates ratings (1 - 10) |
| `RemoveRatingsAsync` | Removes ratings |
| `GetWatchedAsync` | Looks up whether the user watched the given items |
| `GetPlaybackAsync` | Gets the paused playback sessions |
| `RemovePlaybackAsync` | Removes a paused playback session |
