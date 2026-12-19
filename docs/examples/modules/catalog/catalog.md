# Browse the Catalog

In this example we browse the TV shows of a genre page by page, read the details and the episodes of a show, the best anime of the year and the details of a movie.

The details and the episodes only need the Client ID. The best titles, the premieres, the airing titles and the genres also need an access token of a user.

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#CreateClient)]

## Browse by Genre

Filters that are not set match all titles. The response tells whether there is a next page.

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#BrowseByGenre)]

## Show Details and Episodes

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetShowDetails)]

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetEpisodes)]

## Best Anime

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetBestAnime)]

## Movie Details

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs#GetMovieDetails)]

The complete code of this example:

[!code-csharp[](../../../codesnippets/examples/modules/catalog/CatalogExample.cs)]
