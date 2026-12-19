using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Modules.Sync;

internal static class SyncHistoryExample
{
    internal static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Watch History and Ratings Example");
        Console.WriteLine();
        Console.WriteLine("This example marks a movie as watched and rates it, then removes both again.");
        Console.WriteLine("Use a movie that is not in your library yet.");
        Console.WriteLine();

        Console.WriteLine("Please enter your Simkl Client ID:");
        string? clientID = Console.ReadLine();

        Console.WriteLine("Please enter an access token of a Simkl user:");
        string? accessToken = Console.ReadLine();

        Console.WriteLine("Please enter the IMDB ID of a movie (e.g. tt0133093):");
        string? imdbID = Console.ReadLine();

        var client = new SimklClient(clientID!)
        {
            AppName = "simkl-net-examples",
            AppVersion = "1.0",
            UserAgent = "simkl-net-examples/1.0",
            Authorization = SimklAuthorization.CreateWith(accessToken)
        };

        try
        {
            #region AddToHistory
            // Items are identified by their IDs: pass as many as you have, Simkl resolves them to its own record.
            var historyPost = new SimklSyncHistoryPost
            {
                Movies =
                [
                    new SimklSyncHistoryItem
                    {
                        IDs = new SimklIDs { IMDB = imdbID },
                        WatchedAt = DateTime.UtcNow.AddDays(-1)
                    }
                ]
            };

            SimklResponse<SimklSyncAddedResponse> addedResponse = await client.Sync.AddToHistoryAsync(historyPost);
            SimklSyncAddedResponse added = addedResponse.Content!;

            Console.WriteLine($"Movies marked as watched: {added.Added?.Movies}");

            // Items, which Simkl does not find, are not an error: they are returned in NotFound.
            if (added.NotFound?.Movies is { Count: > 0 })
            {
                Console.WriteLine("The movie was not found.");
                return;
            }
            #endregion

            #region AddRating
            var ratingsPost = new SimklSyncRatingsPost
            {
                Movies =
                [
                    new SimklSyncRatingItem
                    {
                        IDs = new SimklIDs { IMDB = imdbID },
                        Rating = 8
                    }
                ]
            };

            SimklResponse<SimklSyncAddedResponse> ratedResponse = await client.Sync.AddRatingsAsync(ratingsPost);
            Console.WriteLine($"Movies rated: {ratedResponse.Content?.Added?.Movies}");
            #endregion

            #region GetRatings
            // Only the movies rated with 7 or more.
            SimklResponse<SimklSyncAllItems> ratingsResponse = await client.Sync.GetRatingsAsync(SimklItemType.Movie, [7, 8, 9, 10]);

            foreach (SimklSyncLibraryItem item in ratingsResponse.Content?.Movies ?? [])
            {
                Console.WriteLine($"{item.Movie?.Title} ({item.Movie?.Year}): {item.UserRating}/10, rated at {item.UserRatedAt}");
            }
            #endregion

            #region RemoveRatingAndHistory
            SimklResponse<SimklSyncDeletedResponse> unratedResponse = await client.Sync.RemoveRatingsAsync(ratingsPost);
            Console.WriteLine($"Ratings removed: {unratedResponse.Content?.Deleted?.Movies}");

            SimklResponse<SimklSyncDeletedResponse> removedResponse = await client.Sync.RemoveFromHistoryAsync(historyPost);
            Console.WriteLine($"Movies removed from the history: {removedResponse.Content?.Deleted?.Movies}");
            #endregion
        }
        catch (SimklException ex)
        {
            ex.WriteExceptionInformation();
        }

        Console.WriteLine();
    }
}
