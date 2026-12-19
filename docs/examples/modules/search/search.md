# Search and Resolve IDs

In this example we search titles by text, find a title by the ID of another site, and resolve an ID to the Simkl ID and the type of the title, to read its details.

With AUTH V2 apps every search requires an access token of a user. Read the [authentication examples](../../auth/oauth-authentication.md) to get one.

[!code-csharp[](../../../codesnippets/examples/modules/search/SearchExample.cs#CreateClient)]

## Search by Text

The results are paged: the response has the number of items and pages.

[!code-csharp[](../../../codesnippets/examples/modules/search/SearchExample.cs#SearchByText)]

## Search by ID

Finds a title by the ID of another site, such as IMDB, TMDB, TVDB or MyAnimeList.

[!code-csharp[](../../../codesnippets/examples/modules/search/SearchExample.cs#SearchByID)]

## Resolve an ID

The redirect resolves an ID, or a title and a year, to the Simkl ID, the type and the page of the title on simkl.com.

[!code-csharp[](../../../codesnippets/examples/modules/search/SearchExample.cs#Redirect)]

With the type and the Simkl ID, the details are read from the module of that type.

[!code-csharp[](../../../codesnippets/examples/modules/search/SearchExample.cs#GetDetails)]

The complete code of this example:

[!code-csharp[](../../../codesnippets/examples/modules/search/SearchExample.cs)]
