using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Modules.Sync;

internal static class SyncLibraryExample
{
    internal static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Sync Library Example");
        Console.WriteLine();

        #region CreateClient
        Console.WriteLine("Please enter your Simkl Client ID:");
        string? clientID = Console.ReadLine();

        Console.WriteLine("Please enter an access token of a Simkl user:");
        string? accessToken = Console.ReadLine();

        var client = new SimklClient(clientID!)
        {
            AppName = "simkl-net-examples",
            AppVersion = "1.0",
            UserAgent = "simkl-net-examples/1.0",
            Authorization = SimklAuthorization.CreateWith(accessToken)
        };
        #endregion

        try
        {
            #region GetActivities
            SimklResponse<SimklSyncActivities> activitiesResponse = await client.Sync.GetActivitiesAsync();
            SimklSyncActivities activities = activitiesResponse.Content!;

            Console.WriteLine($"Last change of the library: {activities.All}");
            Console.WriteLine($"Last change of the watching shows: {activities.TVShows?.Watching}");
            #endregion

            Console.WriteLine();

            #region GetWatchingShows
            SimklResponse<SimklSyncAllItems> showsResponse = await client.Sync.GetAllItemsAsync(SimklItemType.Show, SimklWatchlistStatus.Watching,
                includeNextWatchInfo: true);

            foreach (SimklSyncLibraryItem item in showsResponse.Content?.Shows ?? [])
            {
                Console.WriteLine($"{item.Show?.Title} ({item.Show?.Year}): {item.WatchedEpisodesCount}/{item.TotalEpisodesCount} episodes, next {item.NextToWatch}");
            }
            #endregion

            Console.WriteLine();

            #region GetPlayback
            SimklListResponse<SimklPlaybackSession> playbackResponse = await client.Playback.GetSessionsAsync();

            foreach (SimklPlaybackSession session in playbackResponse)
            {
                string title = session.Movie?.Title ?? session.Show?.Title ?? session.Anime?.Title ?? "Unknown";
                string episode = session.Episode != null ? $" S{session.Episode.Season:00}E{session.Episode.Number:00}" : string.Empty;

                Console.WriteLine($"Paused: {title}{episode} at {session.Progress:0.#}% ({session.PausedAt})");
            }
            #endregion
        }
        catch (SimklException ex)
        {
            ex.WriteExceptionInformation();
        }

        Console.WriteLine();
    }
}
