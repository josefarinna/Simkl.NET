namespace SimklNET
{
    /// <summary>Determines the catalog, from which a random item is picked.</summary>
    [SimklEnum(QueryName = "service", HasQuerySupport = true)]
    public enum SimklRandomService
    {
        /// <summary>An invalid service.</summary>
        Unspecified,

        /// <summary>The whole Simkl catalog. This is Simkl's default.</summary>
        Simkl,

        /// <summary>Items on Netflix. The results have the Netflix ID and URL.</summary>
        Netflix,

        /// <summary>Items on Crunchyroll. The results have the Crunchyroll slug and URL.</summary>
        [SimklEnumMember(JsonValue = "crunchy")]
        Crunchyroll,

        /// <summary>Items on Hulu. The results have the Hulu ID and URL.</summary>
        Hulu
    }
}
