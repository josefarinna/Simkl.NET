namespace SimklNET
{
    /// <summary>Determines what a collaborator can change in a custom list.</summary>
    [SimklEnum]
    public enum SimklCustomListAccessRight
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>Everything, like the owner.</summary>
        Full,

        /// <summary>The privacy.</summary>
        Privacy,

        /// <summary>The list type and the numbering.</summary>
        [SimklEnumMember(DisplayName = "List Type")]
        ListType,

        /// <summary>The default sort.</summary>
        [SimklEnumMember(DisplayName = "Default Sort")]
        DefaultSort,

        /// <summary>The name.</summary>
        Title,

        /// <summary>The description.</summary>
        Description,

        /// <summary>The public tags.</summary>
        [SimklEnumMember(DisplayName = "Public Tags")]
        PublicTags,

        /// <summary>The private tags.</summary>
        [SimklEnumMember(DisplayName = "Private Tags")]
        PrivateTags,

        /// <summary>The background.</summary>
        Background,

        /// <summary>Add titles.</summary>
        Add,

        /// <summary>Suggest titles.</summary>
        Suggest,

        /// <summary>Remove titles.</summary>
        Delete,

        /// <summary>Reorder titles.</summary>
        Rearrange,

        /// <summary>Import titles.</summary>
        Import,

        /// <summary>The public notes of the titles.</summary>
        [SimklEnumMember(DisplayName = "Public Notes")]
        PublicNotes,

        /// <summary>Read the private notes of the titles.</summary>
        [SimklEnumMember(DisplayName = "Read Private Notes")]
        ReadPrivateNotes,

        /// <summary>Edit the private notes of the titles.</summary>
        [SimklEnumMember(DisplayName = "Edit Private Notes")]
        EditPrivateNotes,

        /// <summary>The comments.</summary>
        Comments
    }
}
