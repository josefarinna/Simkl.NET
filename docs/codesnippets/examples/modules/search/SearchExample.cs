using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Modules.Search;

internal static class SearchExample
{
    internal static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Search and Resolve IDs Example");
        Console.WriteLine();

        #region CreateClient
        Console.WriteLine("Please enter your Simkl Client ID:");
        string? clientID = Console.ReadLine();

        Console.WriteLine("Please enter an access token of a Simkl user:");
        string? accessToken = Console.ReadLine();

        // With AUTH V2 apps, the search requires a user token.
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
            #region SearchByText
            Console.WriteLine("Please enter a title to search:");
            string query = Console.ReadLine() ?? string.Empty;

            SimklPagedResponse<SimklSearchResult> searchResponse = await client.Search.SearchByTextAsync(query, SimklSearchType.TV, limit: 5);

            Console.WriteLine($"Found {searchResponse.ItemCount} shows, page 1 of {searchResponse.PageCount}:");

            foreach (SimklSearchResult result in searchResponse)
            {
                Console.WriteLine($"{result.Title} ({result.Year}), Simkl ID {result.IDs?.Simkl}");
            }
            #endregion

            Console.WriteLine();

            #region SearchByID
            // Find a title by the ID of another site.
            SimklListResponse<SimklSearchIDResult> idResponse = await client.Search.SearchByIDAsync(new SimklSearchIDParameters { IMDBID = "tt0903747" });

            foreach (SimklSearchIDResult result in idResponse)
            {
                Console.WriteLine($"tt0903747 is {result.Title} ({result.Year}), a {result.Type?.DisplayName()} with Simkl ID {result.IDs?.Simkl}");
            }
            #endregion

            Console.WriteLine();

            #region Redirect
            // The redirect resolves an ID (or a title and a year) to the Simkl ID, the type and the page on simkl.com.
            SimklResponse<SimklRedirect> redirectResponse = await client.Redirect.ResolveAsync(new SimklRedirectParameters { MALID = 5114 });
            SimklRedirect redirect = redirectResponse.Content!;

            Console.WriteLine($"MAL 5114 is the {redirect.Type?.DisplayName()} {redirect.SimklID}: {redirect.Url}");
            #endregion

            #region GetDetails
            // Then read the details from the module of its type.
            if (redirect.SimklID is uint simklID)
            {
                string? title = redirect.Type switch
                {
                    SimklMediaType.Anime => (await client.Anime.GetAnimeAsync(simklID)).Content?.Title,
                    SimklMediaType.TV => (await client.TV.GetShowAsync(simklID)).Content?.Title,
                    SimklMediaType.Movie => (await client.Movies.GetMovieAsync(simklID)).Content?.Title,
                    _ => null
                };

                Console.WriteLine($"Title: {title}");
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
