namespace SimklNET
{
    /// <summary>
    /// Determines the data returned with the ratings of the titles. The Simkl ID is always returned.
    /// <para>
    /// This enum can be used as a flag and multiple values can be combined. The requested data replaces the default:
    /// combine <see cref="Simkl" /> with the other values to keep the Simkl rating.
    /// </para>
    /// </summary>
    [SimklEnum(QueryName = "fields", HasQuerySupport = true)]
    [Flags]
    public enum SimklRatingsFields
    {
        /// <summary>The Simkl default: only <see cref="Simkl" />.</summary>
        None = 0,

        /// <summary>The Simkl rating, votes and drop rate.</summary>
        Simkl = 1,

        /// <summary>The IMDB and MyAnimeList ratings, if Simkl has them.</summary>
        [SimklEnumMember(JsonValue = "ext")]
        External = 2,

        /// <summary>The Simkl rank of the title within its type.</summary>
        Rank = 4,

        /// <summary>The release status.</summary>
        ReleaseStatus = 8,

        /// <summary>The release year.</summary>
        Year = 16,

        /// <summary>The link to the title on simkl.com.</summary>
        Link = 32
    }
}
