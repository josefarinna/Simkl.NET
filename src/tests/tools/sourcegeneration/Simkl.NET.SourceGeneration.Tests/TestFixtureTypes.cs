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

    [SimklEnum(QueryName = "extended", HasQuerySupport = true)]
    [Flags]
    public enum SimklExtendedInfo
    {
        [SimklEnumMember(JsonValue = "")]
        None = 0,

        Metadata = 1,

        Full = 2,

        Min = 4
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
