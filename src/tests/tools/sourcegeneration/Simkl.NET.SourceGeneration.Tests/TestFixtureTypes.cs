namespace SimklNET
{
    // Fixture types for the source generator tests.
    // The generator resolves enum and payload types from the compilation, so the test sources need them,
    // but the library itself doesn't contain them.

    [SimklEnum(HasPathSupport = true)]
    public enum SimklListType
    {
        Unspecified,

        Personal,

        Official,

        [SimklEnumMember(JsonValue = "watchlists", DisplayName = "Watchlists")]
        Watchlist,

        Recommendations,

        All
    }

    [SimklEnum(HasPathSupport = true)]
    public enum SimklListSortOrder
    {
        Unspecified,

        Popular,

        Likes,

        Comments,

        Items,

        Added,

        Updated
    }

    [SimklEnum(HasPathSupport = true)]
    public enum SimklReactionType
    {
        Unspecified,

        Like,

        Dislike
    }

    [SimklEnum]
    public enum SimklEmptyType
    {
    }

    // The generator doesn't run for this test project, so the extensions, which it generates for the enums above and which the
    // generated requests call, are written here.

    public static class SimklListTypeExtensions
    {
        public static string ToURI(this SimklListType value) => value.ToString().ToLowerInvariant();

        public static string AsPathParameter(this SimklListType value) => value.ToURI();

        public static string AsQuery(this SimklListType value) => "type=" + value.ToURI();
    }

    public static class SimklListSortOrderExtensions
    {
        public static string ToURI(this SimklListSortOrder value) => value.ToString().ToLowerInvariant();

        public static string AsPathParameter(this SimklListSortOrder value) => value.ToURI();

        public static string AsQuery(this SimklListSortOrder value) => "sort=" + value.ToURI();
    }

    public static class SimklReactionTypeExtensions
    {
        public static string ToURI(this SimklReactionType value) => value.ToString().ToLowerInvariant();

        public static string AsPathParameter(this SimklReactionType value) => value.ToURI();
    }

    public class SimklNotePost
    {
        public string? Notes { get; set; }

        public void Validate()
        {
            if (string.IsNullOrEmpty(Notes))
                throw new ArgumentException("notes must not be null or empty", nameof(Notes));
        }
    }
}
