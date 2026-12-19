# Quick Start
[![NuGet Package](https://img.shields.io/nuget/v/Simkl.NET.svg?label=Latest%20Version%20on%20NuGet&color=blue&style=flat)](https://www.nuget.org/packages/Simkl.NET) [![License](https://img.shields.io/badge/License-MIT-blue.svg?style=flat)](https://opensource.org/licenses/MIT)

`Simkl.NET` is a .NET wrapper library for the [Simkl API](https://api.simkl.org/). It lets .NET applications authenticate Simkl users and keep their Simkl library in sync.

## Install latest Simkl.NET package

```ps
dotnet add package Simkl.NET
```

## Get the shows the user is watching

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

Read [Authentication and Authorization](docs/essentials/auth.md) to get an access token for a user.

## What can I do with this library?

- Authenticate Simkl users with the authorization code flow (PKCE) or the device flow
- Check what changed in a user's library since the last sync
- Read the shows, anime and movies of a user's library, with their watch progress
- Mark items as watched, move them between lists, edit watch dates and memos
- Rate items and remove ratings
- Look up whether a user watched given items
- Read and remove paused playback sessions

To use **Simkl.NET**, you need a Client ID from your [Simkl app](https://simkl.com/settings/developer/). Follow the [Simkl API documentation](https://api.simkl.org/) and its terms of use.

## Features
- AUTH V2: authorization code flow with PKCE and device flow
- Complete `/sync` section
- Trending lists, DVD releases and calendars of airing episodes and movie releases
- Scrobble: start, pause, stop and check-in of the playback
- Playback: the paused playback sessions
- Search: by text, by ID, by file name and random picks
- Custom lists: read, create, edit and delete lists, their titles and the favorites
- Ratings: the community ratings of the titles in the user's lists
- Users: settings, watch statistics and recently watched title
- Changes: the catalog items whose metadata changed recently
- TV: details and episodes of TV shows, and the airing, premiering, top-rated and filtered TV shows
- Anime: details and episodes of anime, and the airing, premiering, top-rated and filtered anime
- Movies: details of movies and the movies of a genre, country and year
- Redirect: resolution of external IDs (IMDB, TMDB, TVDB, MAL, ...) to Simkl IDs and redirect links
- Record class models (`SimklSyncAllItems`, `SimklSyncHistoryPost`, `SimklPlaybackSession`, etc.)
- System.Text.Json source generation for reflection-free serialization
- Native AOT (`IsAotCompatible`) and assembly trimming (`IsTrimmable`) support
- `IHttpClientFactory` and dependency injection support with `Simkl.NET.HttpClientFactory`
- Completely asynchronous

## Supported Platforms
- .NET 5.0, .NET 6.0, .NET 7.0, .NET 8.0, .NET 9.0, .NET 10.0, .NET 11.0
- .NET Standard 2.0, .NET Standard 2.1
- .NET Framework >= 4.7.2
- .NET MAUI / iOS / Android / macOS / Mac Catalyst
