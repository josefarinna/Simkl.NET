namespace SimklNET
{
    /// <summary>Determines the order of the custom lists of a user.</summary>
    [SimklEnum(QueryName = "sort", HasQuerySupport = true)]
    public enum SimklCustomListsSortOrder
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>By the last change. This is Simkl's default.</summary>
        Updated,

        /// <summary>By the last change of the name, description or settings.</summary>
        [SimklEnumMember(DisplayName = "Updated Info")]
        UpdatedInfo,

        /// <summary>By the last change of the titles.</summary>
        [SimklEnumMember(DisplayName = "Updated Items")]
        UpdatedItems,

        /// <summary>By the creation date.</summary>
        Created,

        /// <summary>By name.</summary>
        Name,

        /// <summary>By the number of likes.</summary>
        Likes,

        /// <summary>By the number of followers.</summary>
        Followers,

        /// <summary>By the number of comments.</summary>
        Comments,

        /// <summary>By the number of titles.</summary>
        Items,

        /// <summary>By the number of suggestions.</summary>
        Suggested,

        /// <summary>By popularity.</summary>
        Popularity,

        /// <summary>By the revenue of the titles.</summary>
        Revenue,

        /// <summary>By trend.</summary>
        Trending
    }
}
