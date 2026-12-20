# Browse the Catalog

In this example we browse the TV shows of a genre page by page, read the details and the episodes of a show, map its episodes to TMDB, the best anime of the year and the details of a movie.

The details and the episodes only need the Client ID. The best titles, the premieres, the airing titles and the genres also need an access token of a user.

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#CreateClient)]

## Browse by Genre

Filters that are not set match all titles. The response tells whether there is a next page.

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#BrowseByGenre)]

## Show Details and Episodes

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetShowDetails)]

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetEpisodes)]

## TMDB Episode Numbers

Each episode has its TMDB season and episode numbers. Sometimes TMDB lists a part of a Simkl title as another show, like the revival of Will & Grace (Simkl seasons 9 to 11 are seasons 1 to 3 of TMDB show `74321`). `ExternalIDs` of the details lists those TMDB shows, with the Simkl seasons and episodes each one holds, so the numbers of an episode belong to the TMDB show that holds it, or else to the main TMDB show in `IDs`. For anime, `ExternalIDs` also lists the MyAnimeList entries of specials.

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#MapEpisodesToTMDB)]

## Best Anime

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetBestAnime)]

## Movie Details

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetMovieDetails)]

The complete code of this example:

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs)]
