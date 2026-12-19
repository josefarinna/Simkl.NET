namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    // The details are public and cached by Simkl ID, so they don't need the user's token, unlike the genres.
    [SimklGetRequest("movies/{movieID:uint!!}")]
    internal sealed partial class MovieDetailsGetRequest
    {
    }

    // The type segment is always "movies": Simkl ignores any other value.
    [SimklGetRequest("movies/genres/{genre!!}/movies/{country!!}/{year!!}/{sort:SimklGenresSortOrder!!}",
        OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class MoviesGenresGetRequest
    {
        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }
    }
}
