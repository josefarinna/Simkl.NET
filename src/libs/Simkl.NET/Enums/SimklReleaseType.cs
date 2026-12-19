namespace SimklNET
{
    /// <summary>Determines the type of a release of a movie, as on TMDB. Simkl sends the numeric value.</summary>
    [SimklEnum(SupportNumberDeserialization = true)]
    public enum SimklReleaseType
    {
        /// <summary>An invalid release type.</summary>
        Unspecified = 0,

        /// <summary>The premiere, like at a film festival.</summary>
        Premiere = 1,

        /// <summary>A limited release in theaters.</summary>
        LimitedTheatrical = 2,

        /// <summary>The release in theaters.</summary>
        Theatrical = 3,

        /// <summary>The digital release, like on a streaming service or for purchase.</summary>
        Digital = 4,

        /// <summary>The release on DVD or Blu-ray.</summary>
        Physical = 5,

        /// <summary>The first broadcast on TV.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV = 6
    }
}
