namespace SimklNET
{
    /// <summary>Determines the type of an anime.</summary>
    [SimklEnum]
    public enum SimklAnimeType
    {
        /// <summary>An invalid anime type.</summary>
        Unspecified,

        /// <summary>An anime TV series.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>An anime movie.</summary>
        Movie,

        /// <summary>An original video animation.</summary>
        [SimklEnumMember(DisplayName = "OVA")]
        OVA,

        /// <summary>An original net animation.</summary>
        [SimklEnumMember(DisplayName = "ONA")]
        ONA,

        /// <summary>An anime special.</summary>
        Special,

        /// <summary>An anime music video.</summary>
        [SimklEnumMember(JsonValue = "music video", DisplayName = "Music Video")]
        MusicVideo
    }
}
