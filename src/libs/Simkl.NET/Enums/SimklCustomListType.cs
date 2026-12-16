namespace SimklNET
{
    /// <summary>Determines the type of a custom list.</summary>
    [SimklEnum]
    public enum SimklCustomListType
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>A list, which the user curates.</summary>
        Regular,

        /// <summary>A list, which Simkl fills from rules, like ratings. Its titles can't be changed.</summary>
        Auto,

        /// <summary>The favorites of the user, one per media type.</summary>
        Favorite,

        /// <summary>A list, whose titles are ranked by votes.</summary>
        Voting,

        /// <summary>A tier list.</summary>
        Tier,

        /// <summary>An imported list.</summary>
        Import,

        /// <summary>The recommendations of Simkl for the user. It is read-only.</summary>
        Recommendations
    }
}
