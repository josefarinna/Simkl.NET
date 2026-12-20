using Simkl.NET.Examples.Helper;
using SimklNET;

namespace Simkl.NET.Examples.Modules.Catalog;

internal static class CatalogExample
{
    internal static async Task RunAsync()
    {
        Console.WriteLine("Simkl.NET - Browse the Catalog Example");
        Console.WriteLine();

        #region CreateClient
        Console.WriteLine("Please enter your Simkl Client ID:");
        string? clientID = Console.ReadLine();

        Console.WriteLine("Please enter an access token of a Simkl user:");
        string? accessToken = Console.ReadLine();

        // The details and the episodes only need the Client ID. Best, premieres, airing and genres also need a user token.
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
            #region BrowseByGenre
            // Read page by page until there is no next page. Filters that are not set match all shows.
            var genreParameters = new SimklTVGenresParameters
            {
                Genre = "drama",
                Year = "2020s",
                Sort = SimklGenresSortOrder.Rank
            };

            uint page = 1;
            SimklPagedResponse<SimklBrowseItem> genreResponse;

            do
            {
                genreResponse = await client.TV.GetByGenreAsync(genreParameters, page, limit: 20);

                foreach (SimklBrowseItem item in genreResponse)
                {
                    Console.WriteLine($"#{item.Rank} {item.Title} ({item.Year}), Simkl {item.Ratings?.Simkl?.Rating}");
                }

                page++;
            }
            while (genreResponse.HasNextPage && page <= 3);
            #endregion

            Console.WriteLine();

            #region GetShowDetails
            // The Simkl ID of Game of Thrones.
            const uint showID = 17465;

            SimklShowDetails show = (await client.TV.GetShowAsync(showID)).Content!;

            Console.WriteLine($"{show.Title} ({show.YearStartEnd}), {show.Network}, {show.Status}");
            Console.WriteLine($"Genres: {string.Join(", ", show.Genres ?? [])}");
            Console.WriteLine(show.Overview);
            #endregion

            Console.WriteLine();

            #region GetEpisodes
            SimklListResponse<SimklEpisode> episodes = await client.TV.GetEpisodesAsync(showID);

            foreach (SimklEpisode episode in episodes.Where(e => e.Season == 1))
            {
                Console.WriteLine($"S{episode.Season:00}E{episode.Number:00} {episode.Title} ({episode.Date:d})");
            }
            #endregion

            Console.WriteLine();

            #region MapEpisodesToTMDB
            // The Simkl ID of Will & Grace: TMDB lists its revival (Simkl seasons 9 to 11) as another show.
            const uint splitShowID = 1357;

            SimklShowDetails splitShow = (await client.TV.GetShowAsync(splitShowID)).Content!;
            SimklListResponse<SimklEpisode> splitShowEpisodes = await client.TV.GetEpisodesAsync(splitShowID);

            foreach (SimklEpisode episode in splitShowEpisodes.Where(e => e.Number == 1 && e.TMDB is not null))
            {
                // The TMDB numbers are those of the TMDB show in ExternalIDs, which holds the episode, or else of the main TMDB show.
                SimklExternalTitlePart? part = splitShow.ExternalIDs?.TMDB?.FirstOrDefault(p =>
                    p.Seasons!.Any(s => s.Contains(episode.Season ?? 0)) &&
                    (p.Episodes is null || p.Episodes.Any(e => e.Contains(episode.Number ?? 0))));

                string? tmdbShowID = part?.ExternalID ?? splitShow.IDs?.TMDB;

                Console.WriteLine($"S{episode.Season:00}E{episode.Number:00} is TMDB show {tmdbShowID} S{episode.TMDB!.Season:00}E{episode.TMDB.Episode:00}");
            }
            #endregion

            Console.WriteLine();

            #region GetBestAnime
            SimklListResponse<SimklBrowseItem> bestAnime = await client.Anime.GetBestAsync(SimklBestFilter.Year, SimklBestAnimeType.TV);

            foreach (SimklBrowseItem item in bestAnime.Take(5))
            {
                Console.WriteLine($"{item.Title} ({item.Year}): MAL {item.Ratings?.MAL?.Rating}, {item.Votes} votes");
            }
            #endregion

            Console.WriteLine();

            #region GetMovieDetails
            // The Simkl ID of Terminator 3: Rise of the Machines.
            SimklMovieDetails? movie = (await client.Movies.GetMovieAsync(53536)).Content;

            Console.WriteLine($"{movie?.Title} ({movie?.Year}), directed by {movie?.Director}, {movie?.Runtime} minutes");
            #endregion
        }
        catch (SimklException ex)
        {
            ex.WriteExceptionInformation();
        }

        Console.WriteLine();
    }
}
