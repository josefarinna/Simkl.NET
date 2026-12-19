using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Modules.Sync;

internal static class SyncIncrementalExample
{
    internal static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Incremental Sync Example");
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
            #region FullSync
            // The first sync reads the whole library. Store the activities with it: they are the starting point of the next sync.
            SimklSyncActivities lastActivities = (await client.Sync.GetActivitiesAsync()).Content!;
            SimklSyncAllItems library = (await client.Sync.GetAllItemsAsync()).Content!;

            Console.WriteLine($"Library: {library.Shows?.Count ?? 0} shows, {library.Anime?.Count ?? 0} anime, {library.Movies?.Count ?? 0} movies");
            #endregion

            Console.WriteLine();
            Console.WriteLine("Change something in your Simkl library (e.g. mark an episode as watched) and press Enter.");
            Console.ReadLine();

            #region CompareActivities
            // The next syncs first read the activities, which tell when each part of the library last changed.
            SimklSyncActivities activities = (await client.Sync.GetActivitiesAsync()).Content!;

            if (activities.All == lastActivities.All)
            {
                Console.WriteLine("Nothing changed since the last sync.");
                return;
            }
            #endregion

            #region SyncChanges
            // Only request the types that changed, and only the items changed after the last sync.
            if (activities.TVShows?.All != lastActivities.TVShows?.All)
                await SyncChangesAsync(client, SimklItemType.Show, lastActivities.TVShows?.All);

            if (activities.Anime?.All != lastActivities.Anime?.All)
                await SyncChangesAsync(client, SimklItemType.Anime, lastActivities.Anime?.All);

            if (activities.Movies?.All != lastActivities.Movies?.All)
                await SyncChangesAsync(client, SimklItemType.Movie, lastActivities.Movies?.All);

            // Removed items are not returned by a date filter: when a removal happened, read the IDs of the whole list
            // and remove the local items that are no longer in it.
            if (activities.TVShows?.RemovedFromList != lastActivities.TVShows?.RemovedFromList)
            {
                SimklSyncAllItems ids = (await client.Sync.GetAllItemsAsync(SimklItemType.Show, extendedInfo: SimklAllItemsExtendedInfo.SimklIDsOnly)).Content!;
                Console.WriteLine($"A show was removed: the library has {ids.Shows?.Count ?? 0} shows now.");
            }

            // Store these activities as the starting point of the next sync.
            #endregion
        }
        catch (SimklException ex)
        {
            ex.WriteExceptionInformation();
        }

        Console.WriteLine();
    }

    #region SyncChangesMethod
    private static async Task SyncChangesAsync(SimklClient client, SimklItemType type, DateTime? lastChange)
    {
        SimklResponse<SimklSyncAllItems> response = await client.Sync.GetAllItemsAsync(type, dateFrom: lastChange);
        SimklSyncAllItems? changes = response.Content;

        if (changes == null)
            return;

        foreach (SimklSyncLibraryItem item in (changes.Shows ?? []).Concat(changes.Anime ?? []).Concat(changes.Movies ?? []))
        {
            string title = item.Show?.Title ?? item.Movie?.Title ?? "Unknown";
            Console.WriteLine($"Changed: {title} ({item.Status?.DisplayName()}), last watched {item.LastWatchedAt}");
        }
    }
    #endregion
}
