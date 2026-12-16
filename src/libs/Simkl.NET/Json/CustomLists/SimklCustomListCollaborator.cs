namespace SimklNET
{
    /// <summary>A collaborator of a custom list.</summary>
    public record class SimklCustomListCollaborator
    {
        /// <summary>The user.</summary>
        public SimklCustomListUser? User { get; set; }

        /// <summary>What the collaborator can change.</summary>
        public IReadOnlyList<SimklCustomListAccessRight>? Permissions { get; set; }
    }
}
