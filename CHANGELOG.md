# Changelog

All notable changes to Simkl.NET are documented in this file.

## [0.5.0] - Unreleased

### New Features & API Endpoints

- `SimklScrobbleModule.CancelAsync` (`POST /scrobble/cancel`, Simkl API 2026-12-30): cancels the check-in of an item before it is marked as watched, and also removes its running or paused playback. It takes the same item as the check-in and returns `SimklScrobbleAction.Cancel`. When there is nothing to cancel, it throws a `SimklApiConflictException` whose `Error` is `empty`; nothing changed, so it can be treated as already canceled.

### Added & Updated Data Models

- `TotalSpecials`, the number of specials of TV shows and anime (Simkl API 2026-12-19), also on `SimklCatalogItem` (trending files), `SimklCustomListItem` (`GetListAsync`) and `SimklSearchIDResult`.

### Improvements & Fixes

- **JSON serialization**: the serializer context factory finds the context of a type by asking the contexts for it, and caches the result, instead of looking it up in type sets that had to be kept in sync with the contexts by hand. A model only needs to be registered in its context, and the types contained in the models (e.g. the metadata dictionary of `SimklCalendar`) are found too. The array responses are deserialized with the context of the list, instead of the context of its item.
- **Documentation**: the API reference documents the newest target framework (.NET 11) instead of .NET 9. It is computed from the targets of the library (`DocumentationTargetFramework`), so `docfx.json` names no version.
- **CI**: the tests also run on Linux (net11.0), and the packages are only published if they pass there too. The paths of the JSON fixtures are written with `/`. The unused `develop` branch was removed from the workflows and from the public release refs of `version.json`.
- **Dependencies**: `Simkl.NET.HttpClientFactory` depends on `Microsoft.Extensions.Configuration.Abstractions` 6.0.1 for .NET 6 (was 6.0.0). Unused build references were removed: `Microsoft.SourceLink.GitHub` (the .NET SDK includes Source Link since version 8, and the packages still link their sources), `Basic.Reference.Assemblies` and the `System.Net.Http` 4.3.4 package of the .NET Framework tests, which reference the assembly of .NET Framework instead.

## [0.4.0] - 2026-12-21

### New Features & API Endpoints

- `HttpClientFactoryExtensions.HttpClientName` and `NonRedirectingHttpClientName`: the HTTP clients that `AddSimklClient` registers have constant names (`SimklNET` and `SimklNET.NonRedirecting`) instead of a random one, so they can also be configured with `services.AddHttpClient(name)`. Configure `SimklNET`: the non-redirecting client copies its options after all configurations (with its own primary handler), so a configuration of `SimklNET.NonRedirecting` itself is discarded.

### Added & Updated Data Models

- Parts of a title listed on their own (Simkl API 2026-12-19): `SimklShowDetails.ExternalIDs` (TV shows and anime) and `SimklShow.ExternalIDs` (`GetAllItemsAsync` with `SimklAllItemsExtendedInfo.FullSeasonsTMDB`) list the TMDB shows and MyAnimeList entries that each hold part of the title (`SimklExternalIDs`, `SimklExternalTitlePart`), with the Simkl and external seasons and episodes each one covers as `SimklNumberRange`s.
- `SimklEpisode.TMDB`: the TMDB season and episode numbers of each episode of `GetEpisodesAsync` (TV and anime).
- `SimklShowDetails.TotalSpecials`, the number of specials, and `SimklRelatedItem.ReleaseDate`, the release date of the top items of a franchise.
- `SimklCalendarEntry.HasTime` (Simkl API 2026-12-21): `false` when only the day of an entry is known (always for movies). `Date` is then midnight of that day in the home timezone of the calendar (`America/New_York` for TV shows and movies, `Asia/Tokyo` for anime), so show the day in that timezone without a time. `null` in the monthly calendars created before Simkl added it.

### Breaking Changes

- The compiler polyfills `System.Runtime.CompilerServices.RequiredMemberAttribute` and `CompilerFeatureRequiredAttribute` are internal, and only in the .NET Standard, .NET 5 and .NET 6 builds. They were public in every build, so a project on .NET 7 or later that names them (e.g. `typeof(RequiredMemberAttribute)`) failed with CS0433, because .NET has them too. A .NET Framework or .NET Standard project that uses `required` members and relied on them by accident now gets CS0656: add your own polyfill (e.g. the PolySharp package).
- The `System.Text.Json` serializer contexts (`AnimeJsonSerializerContext`, `SyncJsonSerializerContext`, ...) are internal. They were public, but their `Default` instances have neither the snake_case naming nor the enum converters of the library, so they didn't read or write the Simkl JSON: the library creates them with its options.
- `SimklApiException.RequestMessage` is removed: the request message held the `Authorization: Bearer` header and, for the OAuth endpoints, the client secret, the refresh token or the authorization code in its content, which the exception exposed (e.g. to loggers that serialize its properties). `RequestUri` and `HttpMethod` remain.
- `SimklAuthorization.ToString()` doesn't contain the access token anymore (`valid access token (valid until ...)`): use `AccessToken` to get it.
- `SimklClient.AntiForgeryToken` is 32 cryptographically random bytes (Base64url) instead of a GUID, and `CreateAuthorizationUrlWithDefaultState` generates a new one for each URL, so no state is used for two authorizations: read it after creating the URL.
- `SimklApiException.ReasonPhrase` is the reason phrase of the server (e.g. `Not Found`), as documented, instead of the description of the error, which remains in `Message` (e.g. `Simkl API request failed. List Not Found - no custom list with ID 1`).
- `SimklApiAuthenticationException` is abstract and the base class of `SimklApiAuthenticationOAuthException` and `SimklApiAuthenticationDeviceException`, as documented: it was sealed, never thrown, and both derived from `SimklApiException` directly, so `catch (SimklApiAuthenticationException)` caught nothing.
- A `null` text value (e.g. the `ClientID` of `SimklClient` or of an OAuth post) throws an `ArgumentNullException` on all target frameworks, and an empty one an `ArgumentException` with the message of the library: on .NET 8 and later, they threw them without that message.
- `SimklContext`, `SimklDefaultContext` and `BaseModule` are not public anymore, and the modules have no public constructors: a context created with `SimklContext.Create` had the modules of a client, but no way to set its authorization. Use `SimklClient`.
- The numbers of the models are unsigned, as in the rest of the library: the season and episode numbers, the runtimes and the episode and item counts of the sync, playback, scrobble and search by file models (`SimklSyncEpisode`, `SimklSyncWatchedItem`, `SimklSyncCounts`, `SimklPlaybackEpisode`, `SimklScrobbleEpisode`, `SimklSearchFileEpisode`, `SimklMovie.Runtime`, `SimklShow.Runtime`, `SimklCustomListItem`'s counts, `MappedTVDBSeasons`, ...) change from `int?` to `uint?`, and `SimklUserAccount.ID`, `SimklUserRecentlyWatched.ID` and `SimklWatchlistRatings.ID` from `uint` to `uint?`, like the other IDs. Simkl sends no negative values there; years, ratings and error codes stay `int?`. A scrobble with a negative season can't be built anymore, so its validation is removed.
- An empty or whitespace `userAgent` of `new SimklClient(...)` and `SimklClient.Create(...)` throws an `ArgumentException`, like the setter of `SimklClient.UserAgent`: it fell back to the default user agent without notice. Only `null` uses the default.

### Improvements & Fixes

- **Native AOT and trimming**: every request with a JSON body (authentication, history, ratings, scrobble, custom lists, favorites, file search and watched lookup) failed in a Native AOT or trimmed application with `InvalidOperationException` ("Reflection-based serialization has been disabled"), because its body was serialized with reflection. It is now serialized with the source generated serializer context of its declared type (.NET 6 and later). The package also never declared `IsTrimmable` and `IsAotCompatible` (from .NET 6 and .NET 8), so the trimming and AOT analyzers never ran: it declares them now, without warnings.
- **No cookies shared between users**: the message handlers of the HTTP clients (the default ones, shared by every `SimklClient` of the process, and the primary handlers of `AddSimklClient`, shared by every resolved client) stored the cookies of the responses and sent them with the requests of all other clients and users. Simkl sets the `__cflb` load balancer cookie of Cloudflare, also in the token and user endpoints. They don't store cookies anymore; the Simkl API doesn't use them.
- **No secrets in `ToString()`**: the string representations of `SimklPkceChallenge` and of the OAuth posts (`SimklAuthorizationPost`, `SimklAuthorizationRefreshPost`, `SimklAuthorizationRevokePost` and `SimklAuthorizationPollPost`) show their code verifier, authorization code, tokens, device code and client secret as `***`.
- **Escaped path values**: the text values of request paths (the genre, country, network and year of `GetByGenreAsync` of TV, anime and movies, and the genre of `GetTrendingByGenreAsync`) were inserted without escaping, so a value with `/`, `?`, `#` or `..` changed the path, added a query or cut off the `client_id`, e.g. to send the user token to another endpoint. They are escaped now (commas stay, since Simkl reads its lists only with literal commas), and the values `.` and `..`, which remove path segments even escaped, are rejected with `SimklRequestValidationException`. The validations that rejected spaces (path values, client ID, redirect URI, PKCE challenge, state and tokens) also reject other whitespace, such as tabs and line breaks.
- **Device authorization polling** (`PollForAuthorizationAsync`): when the device code expired while polling, it threw `SimklRequestValidationException` (`device code expired unused`) instead of `SimklApiAuthenticationDeviceException`, because the timeout only added up the intervals and not the time of the requests: the expiration is now checked by the clock after each wait. A successful response without an authorization (another status code than 200, no content, or `null`) throws `SimklApiAuthenticationDeviceException` with the URI of the request, instead of a `JsonException`, a `NullReferenceException` (.NET Framework) or an exception without `RequestUri`. Each poll request is disposed, and each response is released before waiting for the next poll.
- **Validation and edge cases**:
  - `AddItemsAsync` of the custom lists accepted only some IDs: a title with only another ID of `SimklIDs` (Letterboxd, Crunchyroll, Trakt slug, ...) was rejected before it was sent.
  - `AddRatingsAsync` threw a `NullReferenceException` for a `null` item; it throws `SimklPostValidationException` now.
  - The IDs no longer lose an ID read from another name (e.g. `tmdbtv`), if the usual name follows with `null`.
  - The redirect no longer reads a season or an episode from the title slug, e.g. of the movie `/movies/1441972/episode-1`, nor from any movie.
  - The implicit `bool` conversion of a `null` response is `false` instead of a `NullReferenceException`, and a paged response without results (`PageCount` 0) has no previous page.
  - `SimklClient.UserAgent` (and the constructors) throw an `ArgumentException` for a value, which isn't a valid `User-Agent` header, instead of a `FormatException` in every request.
  - The error body of a failed request is read without copying it, and a cancellation is no longer hidden while reading it; on .NET Framework, the empty content of a response without content is disposed.
- **Times without a time zone**: a `DateTime` with `DateTimeKind.Unspecified` (e.g. `new DateTime(2026, 5, 1)`) in a query (`dateFrom` of sync, playback and changes) or written by the date converter of the TV, anime and data models was read as a local time and shifted by the time zone of the machine. It is read as UTC now, like the dates of the request bodies; local times are still converted. `SimklAuthorization.CreateWith(createdAt, ...)` reads it the same way and throws `ArgumentOutOfRangeException` for a time before 1970, which wrapped around to a time in the far future. `WatchedAt` and `ExpiresAt` of the scrobble conflict (409) are read in UTC, instead of in the local time of the machine.
- **Serializer contexts**: `GetRecentlyWatchedAsync` failed on .NET 6 and later, if Simkl answered with an array (which its reader accepts), because the list of `SimklUserRecentlyWatched` wasn't in its serializer context. `SimklSyncEpisodeNumber` is now found by the context factory too, and a test checks that the factory finds every model of the contexts in a context, which serializes it.
- **Redirect to specials**: Simkl has no redirect to season 0 (the specials): it reads `season=0` as its default, season 1, so `Season = 0` of `SimklRedirectParameters` led to the episode of season 1 with the same number. `ResolveAsync` and `CreateRedirectUrl` now reject it with `ArgumentOutOfRangeException`. The documentation of `SimklRandomParameters.RatingFrom` and `RatingTo` says that 0 is the same as not setting them, as Simkl reads it.
- **Combined flags**: the extensions of the `[Flags]` enums (`SimklChangesType`, `SimklRatingsFields`, `SimklAllItemsExtendedInfo` and `SimklWatchedExtendedInfo`) only converted single values: `ToJson()` returned `null` and `ToURI()` an empty string for a combination, and `ToSimklChangesType("movies,anime")` (and the methods of the other enums) returned the default value. They now join and split the comma-separated values; a value with an unknown flag still converts to `null`, an empty string or the default value, and `AsQuery()` returns an empty string instead of `type=` without a query value.
- **Numeric enum values**: the JSON converters of the enums that Simkl also sends as numbers (`SimklFinaleType`, `SimklReleaseType` and `SimklWatchlistStatus`) now skip an object or an array instead of leaving the reader inside it, which made the deserialization of the whole response fail.
- **Culture-independent URIs**: the numbers of request paths and queries are formatted with the invariant culture.
- **Dependency injection** (`Simkl.NET.HttpClientFactory`):
  - The HTTP client of the redirect requests takes the configuration of the builder that `AddSimklClient` returns (e.g. a timeout or resilience handlers), except for its primary handler, which doesn't follow redirects. Before, it kept the defaults.
  - `AddSimklClient(configuration)` throws an `ArgumentException` that names the key `SimklNET:ClientID` when the configuration has no client ID, and both overloads throw an `ArgumentNullException` for `services` before registering anything.
  - The package depends on `Microsoft.Extensions.Configuration.Abstractions` and `Microsoft.Extensions.DependencyInjection.Abstractions` instead of the implementations, and its .NET Standard builds no longer depend directly on `System.Text.Json` and `System.Net.Http.Json`, which come through `Simkl.NET`.
  - The default HTTP client provider of a context is created on first use, so the clients of `AddSimklClient` no longer create one that they never use.
- **Compressed responses**: the HTTP clients accept compressed responses (Brotli, gzip and deflate; gzip and deflate on .NET Standard), which the API and the data CDN send: the large ones, like all items of the sync, the episodes of a show or the trending lists, are about four times smaller.
- **Requests disposed**: the request messages (and their content) are disposed when their response is received, also after an error, and after building the URL of a redirect link.
- **Fewer allocations**: the responses that can be an array, an object or `null` (ratings, the best titles, the random pick, the details of a title, the search by file) are parsed once, without a `JsonDocument`, and on .NET Standard without copying them into a string.
- **Argument names**: the argument exceptions named the parameter `argument` or `value` instead of the real one (e.g. the `items` of `AddRatingsAsync`, the `ClientID` of an OAuth post). The authentication methods also document the `ArgumentException` of their text values.
- **Retry-After**: `RetryAfter` of the responses and of `SimklApiRateLimitException` also reads the HTTP date format of the `Retry-After` header (the seconds until then), and its numbers with the invariant culture.
- **Errors without content on .NET Framework**: `ContentHeaders` of a `SimklApiException` for a response without content threw an `ObjectDisposedException` when reading `ContentLength`, and had a `Content-Type: text/plain` that the response didn't have.
- **Optional and mixed responses**: the responses that can be an array, an object or `null` are read again with a UTF-8 BOM, an empty array is not deserialized, and a truncated `{"error": ...}` throws a `JsonException` instead of being read as no items.
- **Device polling**: `PollForAuthorizationAsync` times out as soon as the device code would expire before the next poll, instead of waiting for the whole interval, and an expired code no longer throws a `SimklRequestValidationException` between two polls. A `200 OK` without an authorization (`null` or an empty chunked body) throws the `SimklApiAuthenticationDeviceException` of an unexpected response with its content, instead of failing to read it again or throwing a `JsonException`.
- **Ratings sent as text**: a rating string that is not a finite number (`"NaN"`, `"Infinity"` or out of the range of a `float`) is read as no rating, instead of a value that the serializer cannot write back.
- **Response headers**: a header without values no longer throws while reading the response, and a `Retry-After` date beyond the range of `RetryAfter` (about 136 years) is `uint.MaxValue` instead of overflowing.
- **Dependency injection**: `AddSimklClient` disposes the primary handler that the copied configuration creates for the non-redirecting client before replacing it.
- **Scrobble validation**: a movie, show or anime without a title and with empty IDs (e.g. `new SimklIDs()`), or an episode without a number and with empty IDs, throws a `SimklPostValidationException` before sending it, like one without IDs.
- **Enum extensions**: `AsQuery()` of a value of no member returns no query instead of an empty one (e.g. `sort=`), and `AsQuery()` and `AsPathParameter()` of the `[Flags]` enums use the values of `ToURI()`, so a value with unknown bits has none. In the source generator, a combination of flags with its own member (e.g. `Both = ValueOne | ValueTwo`) is no longer added after its flags, the diagnostics of the enums point at the attribute that causes them, and the omitted optional placeholders of a request path leave no empty segments.
- **Dependency injection**: the defaults of all clients (`ConfigureHttpClientDefaults`) are applied once to the non-redirecting client of `AddSimklClient`, also when they are added before it or when `AddSimklClient` is called again: they were applied twice (e.g. a delegating handler ran twice for each redirect request), and a primary handler set there replaced the one that doesn't follow redirects. Its options are copied from the client `SimklNET` after all configurations.
- **Authorization URL**: `CreateAuthorizationUrlWithDefaultState` keeps `SimklClient.AntiForgeryToken` when an argument is invalid: it replaced the state of the last created URL before validating them, so a failed call made the redirect of that URL fail the state check.
- **Redirect**: a relative `Location` is resolved against the API base URI when the response has no request with an absolute URI (e.g. from a custom handler): it was returned relative, so the target couldn't be read.
- **Secrets in derived records**: `SimklAuthorization` and `SimklDevice` print their members with the tokens and the device code replaced by `***`, so the `ToString()` of a record derived from them doesn't show them.
- **Error objects with status 200**: invalid content after an object with an `error` (e.g. `{"error":"not_found"}x`) throws a `JsonException`, like after an empty array: it was read as no items.
- **API reference**: the documentation job builds `Simkl.NET.HttpClientFactory` too, so its API (`AddSimklClient`, `HttpClientFactoryExtensions`) is in the published reference again. Every public member has XML documentation, also the generated JSON converters of the enums, and the missing documentation is no longer hidden (CS1591).
- **Packages**: each package has its own description, they don't ask to accept the MIT license anymore, and their copyright year is 2026, when the project started.
- **Documentation**: the equality of the models (collections are compared by reference) is documented in the serialization page.
- **Documentation**: new examples for the incremental sync, the watch history and ratings, the search and the resolution of IDs, and browsing the TV, anime and movie catalog.
- **Tests**: the test coverage of the library and the source generator is 99.9%. Unused helpers and unreachable checks were removed, and the source generator no longer validates required `bool` and `DateTime` request members against `null`, and computes the hash code of its cached arrays from their values.

## [0.3.0] - 2026-12-19

### New Features & API Endpoints

- Ratings module (`client.Ratings`): the Simkl, IMDB and MyAnimeList ratings of the titles in the user's lists, filtered by type and list status, with the rank, release status, year and link (`GetWatchlistRatingsAsync`).
- Users module (`client.Users`): the profile, account and preferences of the authorized user (`GetSettingsAsync`), the watch statistics of a user (`GetStatsAsync`) and the title that a user watched last (`GetRecentlyWatchedAsync`).
- Changes module (`client.Changes`): the Simkl IDs of the movies, TV shows and anime whose metadata changed since a date (`GetChangesAsync`).
- TV module (`client.TV`): the details (`GetShowAsync`) and episodes (`GetEpisodesAsync`) of a TV show, and the airing (`GetAiringAsync`), premiering (`GetPremieresAsync`) and top-rated (`GetBestAsync`) TV shows, or those of a genre, type, country, network and year (`GetByGenreAsync`).
- Anime module (`client.Anime`): the details (`GetAnimeAsync`) and episodes (`GetEpisodesAsync`) of an anime, and the airing (`GetAiringAsync`), premiering (`GetPremieresAsync`) and top-rated (`GetBestAsync`) anime, or those of a genre, type, network and year (`GetByGenreAsync`).
- Movies module (`client.Movies`): the details of a movie, with its release dates by country, budget and revenue (`GetMovieAsync`), and the movies of a genre, country and year (`GetByGenreAsync`).

### Added & Updated Data Models

- `SimklWatchlistRatings`, `SimklWatchlistRating` and the enums `SimklRatingsType` and `SimklRatingsFields`.
- `SimklUserSettings` (with `SimklUserProfile`, `SimklUserAccount`, `SimklUserPreferences`, `SimklUserSpoilerSettings`, `SimklUserDefaultWatchedDates`, `SimklUserDashboardSettings` and `SimklUserMyListSettings`), `SimklUserStats` (with `SimklUserMovieStats`, `SimklUserMovieListStats`, `SimklUserShowStats`, `SimklUserShowListStats` and `SimklUserWeekStats`), `SimklUserRecentlyWatched` and the enums `SimklAccountType`, `SimklAnimeTitleLanguage`, `SimklDefaultWatchedDate` and `SimklMyListSortOrder`.
- `SimklChanges` and the enum `SimklChangesType`.
- `SimklShowDetails` (with `SimklAiringSchedule`, `SimklTrailer`, `SimklListStats`, `SimklRelatedItem` and `SimklFranchise`), `SimklEpisode`, `SimklAiringItem`, `SimklAiringEpisode`, `SimklBrowseItem`, `SimklTVGenresParameters` and the enums `SimklEpisodeType`, `SimklTrailerType`, `SimklAiringSortOrder`, `SimklPremieresFilter`, `SimklPremieresTVType`, `SimklBestFilter`, `SimklBestTVType`, `SimklGenresTVType` and `SimklGenresSortOrder`.
- `SimklAnimeDetails` (with `SimklAnimeRelation`), `SimklAnimeGenresParameters` and the enums `SimklPremieresAnimeType`, `SimklBestAnimeType` and `SimklGenresAnimeType`.
- `SimklMovieDetails` (with `SimklMovieReleases` and `SimklMovieRelease`), `SimklMovieGenresParameters` and the enum `SimklReleaseType`.
- `SimklIDs.MDL`, the MyDramaList ID.
- TMDB episodes: `SimklSyncHistoryItem.UseTMDBSeasons` and `SimklShow.UseTMDBSeasons` (scrobble) send TMDB season and episode numbers, and the TMDB episode ID (`SimklIDs.TMDB` of the episode) identifies an episode in the history and in scrobbles. `SimklAllItemsExtendedInfo.FullSeasonsTMDB` returns the TMDB numbers of each episode in `SimklSyncLibraryEpisode.TMDB` (`SimklSyncEpisodeNumber`, the new base of `SimklSyncTVDBEpisodeNumber`).

### Breaking Changes

- `SimklAllItemsExtendedInfo` is a `[Flags]` enumeration, so its values can be combined (e.g. `FullAnimeSeasons | FullSeasonsTMDB`): `SimklIDsOnly` is now 4 and `IDsOnly` 8, so code compiled against an earlier version must be recompiled.

### Improvements & Fixes

- A paged response, which Simkl answers with `null`, has an empty list as content instead of no content.
- `HasNextPage` of a paged response is `false` from page 20, the last page that Simkl returns, so a loop over the pages doesn't get page 20 again and again.
- A rating, which Simkl returns as `"-"`, is read as `null` instead of failing.
- The TMDB, TVDB, Trakt and Letterboxd IDs, which Simkl names differently for some anime and in the search by file (like `moviedb` or `tmdbtv`), are read into `SimklIDs.TMDB`, `TVDB`, `TVDBSlug`, `TraktSlug` and `Letterboxd`.
- **Tests**
  - Module tests verify the request content sent to every endpoint (also that `DELETE` requests have none), and JSON tests verify the serialization of every request model against `_request.json` and `_request_minimal.json` fixtures.
  - Models, which only Simkl returns, are no longer tested with writer tests; a new test checks that every enum of a model has its JSON converter registered.

## [0.2.0] - 2026-12-16

### New Features & API Endpoints

- Trending module (`client.Trending`): trending movies, TV shows and anime of today, this week or this month (`GetTrendingAsync`, `GetTrendingItemsAsync`), the trending lists by genre (`GetGenresAsync`, `GetTrendingByGenreAsync`) and the latest DVD releases (`GetDVDReleasesAsync`).
- Calendar module (`client.Calendar`): airing TV and anime episodes and movie releases from yesterday to the next 33 days (`GetCalendarAsync`) or of a month (`GetMonthCalendarAsync`), from the v2 calendar files.
- Requests for the static files of `data.simkl.in`, which carry the same `client_id`, `app-name`, `app-version` and `User-Agent` as the API requests.
- Redirect module (`client.Redirect`): resolves an item by any of its IDs or its title to its Simkl ID, type, season and episode (`ResolveAsync`), and creates redirect links to Simkl, the trailer, a tweet or the "mark as watched" action (`CreateRedirectUrl`).
- Scrobble module (`client.Scrobble`): `StartAsync`, `PauseAsync`, `StopAsync` and `CheckinAsync`, with the minimum progress (`min_progress`) and rewatches (`allow_rewatch`) on stop and check-in.
- Playback module (`client.Playback`): the paused playback sessions (`GetSessionsAsync`, `RemoveSessionAsync`), which were in the sync module, as in the Simkl API documentation.
- Search module (`client.Search`): search by text with paging (`SearchByTextAsync`), by any ID or the exact title (`SearchByIDAsync`), by file name (`SearchByFileAsync`) and random picks with filters (`GetRandomAsync`).
- Custom lists module (`client.CustomLists`, beta, Simkl PRO or VIP): read a list with a page of its titles (`GetListAsync`) and the lists of a user (`GetUserListsAsync`), create, edit and delete lists (`CreateListAsync`, `UpdateListAsync`, `DeleteListAsync`), add and remove titles (`AddItemsAsync`, `RemoveItemsAsync`) and favorites (`AddFavoritesAsync`, `RemoveFavoritesAsync`).
- The redirect requests use an HTTP client, which doesn't follow redirects: the default one and, with `AddSimklClient`, a second named client (`<name>.NonRedirecting`). With other clients, the target is read from the followed request.

### Added & Updated Data Models

- `SimklCatalogItem`: a movie, TV show or anime with its metadata and statistics, with `SimklAlternativeTitle`, `SimklRatings`, `SimklRating` and `SimklStudio`.
- `SimklTrending` and `SimklTrendingGenre`.
- `SimklCalendar` (with `GetItem`), `SimklCalendarEntry` and `SimklCalendarEpisode`.
- `SimklIDs.SimklID`, the Simkl ID as named by the trending and calendar files (`simkl_id`).
- Enums `SimklTrendingPeriod`, `SimklTrendingSize`, `SimklCalendarType` and `SimklFinaleType`. `SimklMediaType` can now be used in URIs.
- `SimklRedirect`, `SimklRedirectParameters` and the enums `SimklRedirectTarget` and `SimklRedirectItemType`.
- `SimklScrobblePost`, `SimklScrobble`, `SimklScrobbleEpisode` and the enum `SimklScrobbleAction`.
- `SimklRewatchStatus` has the rewatch results of a scrobble: `FirstWatch`, `TooSoon`, `NotEligible` and `ProRequired`.
- `SimklApiConflictException.WatchedAt` and `ExpiresAt` (and `SimklErrorResponse.WatchedAt` and `ExpiresAt`), set when a scrobble was already stopped in the last hour.

- `SimklSearchResult`, `SimklSearchIDResult`, `SimklSearchMALEntry`, `SimklSearchFileResult`, `SimklSearchFileEpisode`, `SimklSearchFilePost`, `SimklRandomItem`, `SimklSearchIDParameters`, `SimklRandomParameters` and the enums `SimklSearchType`, `SimklSearchSortOrder`, `SimklSearchIDType`, `SimklSearchFileType` and `SimklRandomService`.
- `SimklRating.Rank`: the MyAnimeList rank in the ratings of a text search.
- `SimklCustomList`, `SimklCustomLists`, `SimklCustomListItem`, `SimklCustomListDescription`, `SimklCustomListUser`, `SimklCustomListCounts`, `SimklCustomListTopItem`, `SimklCustomListCollaborator`, `SimklCustomListCollectionInfo`, `SimklCustomListCollectionEntry`, `SimklCustomListPagination`, `SimklCustomListItemNote`, `SimklCustomListItemsResponse`, `SimklCustomListSummary`, `SimklFavoriteLists`, `SimklCustomListWrongTypeItem`, the posts `SimklCustomListPost`, `SimklCustomListCollaboratorPost`, `SimklCustomListItemsPost`, `SimklCustomListItemPost` and `SimklCustomListSeasonPost`, and the enums `SimklCustomListMediaType`, `SimklCustomListType`, `SimklCustomListPrivacy`, `SimklCustomListRole`, `SimklCustomListAccessRight`, `SimklCustomListsSortOrder` and `SimklSortDirection`.
- `SimklRating.DropRate`: the share of users who dropped a title, in the Simkl ratings of the titles of a custom list.

### Breaking Changes

- `SimklSyncModule.GetPlaybackAsync` and `RemovePlaybackAsync` were removed: use `client.Playback.GetSessionsAsync` and `RemoveSessionAsync`.

### Improvements & Fixes

- `SimklResponse.IsSuccess` is also true for the redirect status codes of the requests that read the redirect.

## [0.1.0] - 2026-12-13

First version of Simkl.NET, a .NET wrapper for the [Simkl API](https://api.simkl.org/).

### New Features & API Endpoints

- `SimklClient` with the client ID, client secret, app name, app version and User-Agent that Simkl requires on every request.
- AUTH V2 module (`client.Auth`):
  - Authorization Code flow with PKCE (`CreateAuthorizationUrl`, `GetAuthorizationAsync`).
  - Device flow (`GenerateDeviceAsync`, `PollForAuthorizationAsync`), handling `authorization_pending` and `slow_down`.
  - Token refresh (`RefreshAuthorizationAsync`) and revocation (`RevokeAuthorizationAsync`).
- Sync module (`client.Sync`): activities, all items, add to list, history (add, remove, edit dates, edit memos), ratings (get, add, remove), watched lookup and playback sessions (get, remove).
- `Simkl.NET.HttpClientFactory` package with `AddSimklClient` for `IHttpClientFactory` and dependency injection.

### Improvements & Fixes

- Exceptions for every documented status code, including `SimklApiClientIDFailedException` (412) and `SimklApiRateLimitException` (429) with `RetryAfter`, `RateLimitLimit`, `RateLimitRemaining` and `IsPerSecondLimit`.
- `System.Text.Json` source generation, Native AOT and trimming support.