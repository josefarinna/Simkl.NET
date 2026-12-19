# Simkl.NET

[![NuGet Package](https://img.shields.io/nuget/v/Simkl.NET.svg?label=Latest%20Version%20on%20NuGet&color=blue&style=flat)](https://www.nuget.org/packages/Simkl.NET)
[![License](https://img.shields.io/badge/License-MIT-blue.svg?style=flat)](https://opensource.org/licenses/MIT)
[![codecov](https://codecov.io/github/josefarinna/Simkl.NET/graph/badge.svg?token=R66P6V55FL)](https://codecov.io/github/josefarinna/Simkl.NET)

`Simkl.NET` is a .NET wrapper library for the [Simkl API](https://api.simkl.org/). It lets .NET applications authenticate Simkl users and keep their Simkl library in sync: watch history, watchlists, ratings, memos and paused playback sessions.

To use it, you need a Client ID from your [Simkl app](https://simkl.com/settings/developer/).

## Features

- **AUTH V2**: authorization code flow with PKCE and device flow, including token refresh and revocation.
- **Sync**: every endpoint of the Simkl `/sync` section.
- **Trending and calendar**: the trending lists (by period, type and genre), the DVD releases and the calendars of airing episodes and movie releases.
- **Scrobble**: start, pause, stop and check-in of the playback, which mark items as watched and save paused playbacks.
- **Playback**: the paused playback sessions, which any device can resume.
- **Search**: by text (paged), by any ID, by file name, and random picks.
- **Custom lists**: read, create, edit and delete custom lists, their titles and the favorites (beta, Simkl PRO or VIP).
- **Ratings**: the community ratings of the titles in the user's lists.
- **Users**: the settings of the authorized user, the watch statistics and the recently watched title of a user.
- **Changes**: the movies, TV shows and anime whose metadata changed recently, to refresh the titles in the user's lists.
- **TV**: the details and episodes of TV shows, and the airing, premiering and top-rated TV shows, or those of a genre, country, network and year.
- **Anime**: the details (with studios, related anime and alternative titles) and episodes of anime, and the airing, premiering and top-rated anime, or those of a genre, type, network and year.
- **Movies**: the details of movies (with release dates by country, budget and revenue), and the movies of a genre, country and year.
- **Redirect**: resolves IMDB, TMDB, TVDB, MAL and other IDs to Simkl IDs, and creates links to Simkl, trailers, tweets and the "mark as watched" action.
- **Record class models**: strongly-typed `record class` models (`SimklSyncAllItems`, `SimklSyncHistoryPost`, `SimklPlaybackSession`, etc.).
- **System.Text.Json source generation**: reflection-free serialization with `System.Text.Json`.
- **Native AOT and trimming**: the library is `IsAotCompatible` and `IsTrimmable`.
- **Asynchronous**: every request is `async` and accepts a `CancellationToken`.
- **Dependency injection**: `Simkl.NET.HttpClientFactory` registers `SimklClient` with `IHttpClientFactory`.

## Modules

| Module | Property | Description |
|---|---|---|
| **Auth** | `client.Auth` | AUTH V2: authorization code with PKCE, device flow, refresh and revoke |
| **Sync** | `client.Sync` | Activities, library items, list status, history, memos, ratings and watched lookup |
| **Trending** | `client.Trending` | Trending movies, TV shows and anime by period and genre, and the latest DVD releases |
| **Calendar** | `client.Calendar` | Airing TV and anime episodes and movie releases, for the next days or a month |
| **Scrobble** | `client.Scrobble` | Start, pause, stop and check-in of the playback of movies and episodes |
| **Playback** | `client.Playback` | Paused playback sessions (get, remove) |
| **Search** | `client.Search` | Search by text, by ID and by file name, and random picks |
| **Custom lists** | `client.CustomLists` | Custom lists of the users and their titles, and the favorites |
| **Ratings** | `client.Ratings` | Simkl, IMDB and MyAnimeList ratings of the titles in the user's lists |
| **Users** | `client.Users` | User settings, watch statistics and recently watched title |
| **Changes** | `client.Changes` | Simkl IDs of the catalog items whose metadata changed recently |
| **TV** | `client.TV` | Details and episodes of TV shows, and lists of airing, premiering, top-rated and filtered TV shows |
| **Anime** | `client.Anime` | Details and episodes of anime, and lists of airing, premiering, top-rated and filtered anime |
| **Movies** | `client.Movies` | Details of movies and lists of movies by genre, country and year |
| **Redirect** | `client.Redirect` | Resolves any ID or title to its Simkl ID, and creates redirect links to Simkl |

## Supported Platforms

| Platform | Supported Versions |
|---|---|
| **.NET** | .NET 5.0, 6.0, 7.0, 8.0, 9.0, 10.0, 11.0 |
| **.NET Standard** | .NET Standard 2.0, .NET Standard 2.1 |
| **.NET Framework** | .NET Framework >= 4.7.2 |
| **Mobile & Cross-Platform** | .NET MAUI, Android, iOS, macOS, Mac Catalyst |

## Quick Start

### Installation

```bash
dotnet add package Simkl.NET
```

### Get the shows the user is watching

```csharp
using SimklNET;

var client = new SimklClient("Your Simkl Client ID")
{
    AppName = "my-app",
    AppVersion = "1.0",
    UserAgent = "my-app/1.0",
    Authorization = SimklAuthorization.CreateWith("An existing access token")
};

try
{
    SimklResponse<SimklSyncAllItems> response = await client.Sync.GetAllItemsAsync(SimklItemType.Show, SimklWatchlistStatus.Watching);

    foreach (SimklSyncLibraryItem item in response.Content?.Shows ?? [])
    {
        Console.WriteLine($"{item.Show?.Title}: {item.WatchedEpisodesCount}/{item.TotalEpisodesCount} episodes, next {item.NextToWatch}");
    }
}
catch (SimklException ex)
{
    Console.WriteLine($"Simkl API Error: {ex.Message}");
}
```

See the [authentication guide](https://josefarinna.github.io/Simkl.NET/docs/essentials/auth.html) to get an access token.

## Documentation

- [Documentation](https://josefarinna.github.io/Simkl.NET/)
- [Changelog](https://github.com/josefarinna/Simkl.NET/blob/main/CHANGELOG.md)
- [Simkl API Documentation](https://api.simkl.org/)

## License

`Simkl.NET` is licensed under the [MIT License](LICENSE.md).
