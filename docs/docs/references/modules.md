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

The paused playback sessions are in the [Playback](#playback) module.

## Trending

This module contains all methods of the Simkl API [Trending](https://api.simkl.org/api-reference/trending) section. None of them require OAuth authorization.

The lists are static files on Simkl's CDN (`data.simkl.in`): they do not count against any rate limit and are cached for up to one hour. Simkl requires an attribution ("Trending on Simkl") wherever the data is shown.

Access this module via [`SimklClient.Trending`](xref:SimklNET.SimklClient.Trending).

| Method | Description |
|---|---|
| `GetTrendingAsync` | Gets the trending movies, TV shows and anime of today, this week or this month, in one response |
| `GetTrendingItemsAsync` | Gets the trending movies, TV shows or anime of today, this week or this month |
| `GetGenresAsync` | Gets the genres with a trending list of this month |
| `GetTrendingByGenreAsync` | Gets the trending items of a genre this month |
| `GetDVDReleasesAsync` | Gets the movies with the latest DVD and digital releases |

## Calendar

This module contains all methods of the Simkl API [Calendar](https://api.simkl.org/api-reference/calendar) section. None of them require OAuth authorization.

The calendars are static files on Simkl's CDN (`data.simkl.in`), regenerated every 6 hours. Each calendar has its entries (`Calendar`) and the titles they belong to (`Metadata`); `SimklCalendar.GetItem` gets the title of an entry.

Access this module via [`SimklClient.Calendar`](xref:SimklNET.SimklClient.Calendar).

| Method | Description |
|---|---|
| `GetCalendarAsync` | Gets the airing TV or anime episodes, or the movie releases, from yesterday to the next 33 days |
| `GetMonthCalendarAsync` | Gets the calendar of a month, from July 2024 to three months from now |

## Redirect

This module contains all methods of the Simkl API [Redirect & deep-linking](https://api.simkl.org/api-reference/redirect) section. None of them require OAuth authorization.

The redirect finds an item by any of its IDs (Simkl, IMDB, TMDB, TVDB, MAL, AniDB, AniList, Kitsu, ...) or by its title, and redirects to its page on simkl.com, its trailer, a prefilled tweet or the action that marks it as watched. Simkl blocks clients that send more than a few thousand redirect requests a day, so cache the resolved Simkl IDs instead of mapping IDs in bulk.

Access this module via [`SimklClient.Redirect`](xref:SimklNET.SimklClient.Redirect).

| Method | Description |
|---|---|
| `ResolveAsync` | Reads the target of the redirect without following it: the URL and, for a page on simkl.com, the Simkl ID, type, season and episode |
| `CreateRedirectUrl` | Creates the URL of the redirect, for a link that the user opens in a browser (required for `SimklRedirectTarget.Watched`, which needs the user's Simkl session) |

## Scrobble

This module contains all methods of the Simkl API [Scrobble](https://api.simkl.org/api-reference/scrobble) section. All of them require OAuth authorization with the `SimklAccessScope.ReadWrite` scope.

Send one request per player event, never on a timer: play or resume → `StartAsync`, pause → `PauseAsync`, stop, close or end → `StopAsync`, next episode → `StopAsync` and `StartAsync`. Seeking needs no request. A stop at or above 80% (or the `minProgress` you pass) marks the item as watched; below it, the progress is saved as a paused playback, which any device can read with `client.Playback.GetSessionsAsync` and resume with `StartAsync`.

A stop of an item, which was already scrobbled in the last hour, throws a `SimklApiConflictException` with `WatchedAt` and `ExpiresAt`: treat it as already watched. Simkl locks the scrobbles of a user for 20 seconds while one runs; a request in that time throws a `SimklApiBadRequestException` with `Error` `RATE_LIMIT`, which is retried shortly.

Access this module via [`SimklClient.Scrobble`](xref:SimklNET.SimklClient.Scrobble).

| Method | Description |
|---|---|
| `StartAsync` | Starts or resumes the playback of a movie or an episode, shown as "watching now" |
| `PauseAsync` | Saves the progress as a paused playback, which can be resumed on any device |
| `StopAsync` | Stops the playback: marks the item as watched from the minimum progress (with optional rewatches), or saves a paused playback |
| `CheckinAsync` | Checks in an item: Simkl marks it as watched, when its runtime has passed |

## Playback

This module contains all methods of the Simkl API [Playback](https://api.simkl.org/api-reference/playback) section. All of them require OAuth authorization.

A playback session is a saved pause point ("Continue Watching"), not watch history: the [Scrobble](#scrobble) module creates it with `PauseAsync`, or with `StopAsync` below the watched threshold. Simkl keeps one session per item and deletes them after 7 days (Free), 30 days (PRO) or 90 days (VIP). To sync them across devices, only fetch them again when `SimklSyncMediaActivities.Playback` of `client.Sync.GetActivitiesAsync` changed.

Access this module via [`SimklClient.Playback`](xref:SimklNET.SimklClient.Playback).

| Method | Description |
|---|---|
| `GetSessionsAsync` | Gets the paused playback sessions, optionally filtered by type and pause date |
| `RemoveSessionAsync` | Removes a paused playback session |

## Search

This module contains all methods of the Simkl API [Search](https://api.simkl.org/api-reference/search) section. All of them require OAuth authorization; the search by file needs the `SimklAccessScope.ReadWrite` scope.

Prefer IDs over text: when you have any ID, use `SearchByIDAsync` (or the [Redirect](#redirect) module) and cache the found Simkl IDs. The search by file is for the files a player opens, not for scanning whole libraries, which Simkl throttles.

Access this module via [`SimklClient.Search`](xref:SimklNET.SimklClient.Search).

| Method | Description |
|---|---|
| `SearchByTextAsync` | Searches movies, TV shows and anime by their titles, with paging, sorting and optional extended info |
| `SearchByIDAsync` | Finds an item by any of its IDs (Simkl, IMDB, TMDB, TVDB, MAL, AniList, ...) or its exact title |
| `SearchByFileAsync` | Recognizes the movie, TV show or episode of a file name |
| `GetRandomAsync` | Picks random items, filtered by service, type, genres, country, years, ratings and rank |

## Custom Lists

This module contains all methods of the Simkl API [Lists](https://api.simkl.org/api-reference/lists) section. All of them require OAuth authorization, and the writes the `SimklAccessScope.ReadWrite` scope.

Custom lists are in beta and need a Simkl PRO or VIP account. Send the writes one at a time, at most one per second: a concurrent write fails with `rate_limit`. Use the `custom_lists` activities of `client.Sync.GetActivitiesAsync` to know when to read the lists again.

Access this module via [`SimklClient.CustomLists`](xref:SimklNET.SimklClient.CustomLists).

| Method | Description |
|---|---|
| `GetListAsync` | Gets a list with a page of its titles, sorted and with optional extended info |
| `GetUserListsAsync` | Gets the lists of a user, or the lists that the user follows or collaborates on |
| `CreateListAsync` | Creates a list |
| `UpdateListAsync` | Edits the settings of a list |
| `DeleteListAsync` | Deletes a list |
| `AddItemsAsync` | Adds titles to a list, or moves them and changes their notes |
| `RemoveItemsAsync` | Removes titles from a list |
| `AddFavoritesAsync` | Adds titles to the favorites |
| `RemoveFavoritesAsync` | Removes titles from the favorites |

## Ratings

This module contains all methods of the Simkl API [Ratings](https://api.simkl.org/api-reference/ratings) section. It requires OAuth authorization.

It returns the community ratings (Simkl, IMDB and MyAnimeList) of the titles in the user's lists. The user's own ratings are in the [Sync](#sync) module, and the ratings of a single title in its details.

Access this module via [`SimklClient.Ratings`](xref:SimklNET.SimklClient.Ratings).

| Method | Description |
|---|---|
| `GetWatchlistRatingsAsync` | Gets the ratings of the titles in the user's lists, filtered by type and list status, with optional rank, release status, year and link |

## Users

This module contains all methods of the Simkl API [Users](https://api.simkl.org/api-reference/users) section. All of them require OAuth authorization.

The settings rarely change: cache them, and get them again only when the `settings` activity of `client.Sync.GetActivitiesAsync` changes. The statistics are computed on each request, which makes them the most expensive request of the Simkl API: only get them when the user asks for them. Both methods with a user ID take the numeric Simkl user ID; for the authorized user, use `Account.ID` of the settings.

Access this module via [`SimklClient.Users`](xref:SimklNET.SimklClient.Users).

| Method | Description |
|---|---|
| `GetSettingsAsync` | Gets the profile, account and preferences of the authorized user |
| `GetStatsAsync` | Gets the watched time and the number of movies, TV shows, anime and episodes in each list of a user |
| `GetRecentlyWatchedAsync` | Gets the title that a user watched last, with its poster and fanart |

## Changes

This module contains the method of the Simkl API [Changes](https://api.simkl.org/api-reference/simkl/get-changes) section. It requires OAuth authorization.

Use it to refresh the titles in the user's lists: get the changes since the last call, keep the IDs of the active items of the user (watching, plan to watch, on hold) and get only those details again. Call it at most once a day per user, on a user event such as the app start or a manual refresh, never on a background timer. Simkl returns the changes of the last 14 days at most, leaves out the items changed in the last 5 minutes and caps a response at 50,000 IDs.

Access this module via [`SimklClient.Changes`](xref:SimklNET.SimklClient.Changes).

| Method | Description |
|---|---|
| `GetChangesAsync` | Gets the Simkl IDs of the movies, TV shows and anime whose metadata changed since a date |

## TV

This module contains all methods of the Simkl API [TV](https://api.simkl.org/api-reference/tv) section. The details and episodes of a TV show don't require OAuth authorization; the lists do.

All IDs are Simkl IDs: if you only have an IMDB, TMDB or TVDB ID, resolve it with the [Redirect](#redirect) module first. For widgets and home screens, prefer the [Calendar](#calendar) module to `GetAiringAsync`, and for the most watched TV shows of a genre this month, `client.Trending.GetTrendingByGenreAsync` to `GetByGenreAsync`: those files are cached and don't count against any rate limit.

Access this module via [`SimklClient.TV`](xref:SimklNET.SimklClient.TV).

| Method | Description |
|---|---|
| `GetShowAsync` | Gets the full details of a TV show, with its ratings, trailers, recommendations and similar titles |
| `GetEpisodesAsync` | Gets all episodes and specials of a TV show |
| `GetAiringAsync` | Gets the TV shows with an episode that airs today or on another day |
| `GetPremieresAsync` | Gets the recent or upcoming premieres from the US and Canada, with paging |
| `GetBestAsync` | Gets up to 60 top-rated, most voted or most watched TV shows |
| `GetByGenreAsync` | Gets the TV shows of a genre, type, country, network and year, sorted and with paging |

## Anime

This module contains all methods of the Simkl API [Anime](https://api.simkl.org/api-reference/anime) section. The details and episodes of an anime don't require OAuth authorization; the lists do.

All IDs are Simkl IDs: if you only have a MAL, AniDB, AniList, Kitsu or TVDB ID, resolve it with the [Redirect](#redirect) module first. The episodes of anime are numbered without seasons, as on AniDB; `SimklEpisode.TVDB` has the season and episode numbers of TVDB.

Access this module via [`SimklClient.Anime`](xref:SimklNET.SimklClient.Anime).

| Method | Description |
|---|---|
| `GetAnimeAsync` | Gets the full details of an anime, with its studios, related anime, alternative titles, ratings, trailers and recommendations |
| `GetEpisodesAsync` | Gets all episodes and specials of an anime |
| `GetAiringAsync` | Gets the anime with an episode that airs today or on another day |
| `GetPremieresAsync` | Gets the recent or upcoming premieres, with paging |
| `GetBestAsync` | Gets up to 60 top-rated, most voted or most watched anime |
| `GetByGenreAsync` | Gets the anime of a genre, type, network and year, sorted and with paging |

## Movies

This module contains all methods of the Simkl API [Movies](https://api.simkl.org/api-reference/movies) section. The details of a movie don't require OAuth authorization; the movies of a genre do.

All IDs are Simkl IDs: if you only have an IMDB, TMDB or TVDB ID, resolve it with the [Redirect](#redirect) module first.

Access this module via [`SimklClient.Movies`](xref:SimklNET.SimklClient.Movies).

| Method | Description |
|---|---|
| `GetMovieAsync` | Gets the full details of a movie, with its release dates by country, budget, revenue, ratings, trailers and recommendations |
| `GetByGenreAsync` | Gets the movies of a genre, country and year, sorted and with paging |
