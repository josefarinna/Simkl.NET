namespace SimklNET
{
    /// <summary>Determines the language, in which the user wants to see the titles of anime.</summary>
    [SimklEnum]
    public enum SimklAnimeTitleLanguage
    {
        /// <summary>An invalid language.</summary>
        Unspecified,

        /// <summary>The English titles.</summary>
        [SimklEnumMember(JsonValue = "en")]
        English,

        /// <summary>The romanized Japanese titles.</summary>
        Romaji,

        /// <summary>The titles in their native script.</summary>
        Native
    }
}
