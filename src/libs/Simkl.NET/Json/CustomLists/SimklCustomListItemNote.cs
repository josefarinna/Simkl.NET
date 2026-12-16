namespace SimklNET
{
    /// <summary>The notes of a title of a custom list. In a post, an empty string clears a note.</summary>
    public record class SimklCustomListItemNote
    {
        /// <summary>The public note, up to 4096 characters.</summary>
        public string? Public { get; set; }

        /// <summary>The private note of the owner, up to 4096 characters.</summary>
        public string? Private { get; set; }
    }
}
