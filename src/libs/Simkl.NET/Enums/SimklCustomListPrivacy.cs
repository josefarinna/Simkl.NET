namespace SimklNET
{
    /// <summary>Determines who can see a custom list.</summary>
    [SimklEnum]
    public enum SimklCustomListPrivacy
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>Everyone. The list is shown in the user's lists and in browse. This is Simkl's default.</summary>
        Public,

        /// <summary>Everyone with the list ID. The list is not shown in browse, nor to others in the user's lists.</summary>
        Unlisted,

        /// <summary>Only the owner and the collaborators.</summary>
        Private
    }
}
