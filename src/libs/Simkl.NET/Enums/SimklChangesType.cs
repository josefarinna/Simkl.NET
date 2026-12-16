namespace SimklNET
{
    /// <summary>
    /// Determines the types of the changed catalog items.
    /// <para>This enum can be used as a flag and multiple values can be combined.</para>
    /// </summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    [Flags]
    public enum SimklChangesType
    {
        /// <summary>The Simkl default: movies, TV shows and anime.</summary>
        None = 0,

        /// <summary>Movies.</summary>
        Movies = 1,

        /// <summary>TV shows.</summary>
        Shows = 2,

        /// <summary>Anime.</summary>
        Anime = 4
    }
}
