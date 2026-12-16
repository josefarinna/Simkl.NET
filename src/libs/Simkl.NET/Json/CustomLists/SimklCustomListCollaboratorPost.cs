namespace SimklNET
{
    /// <summary>A collaborator of a custom list, which is created or edited.</summary>
    public record class SimklCustomListCollaboratorPost
    {
        /// <summary>The user ID of the collaborator. Required.</summary>
        public uint User { get; set; }

        /// <summary>What the collaborator can change. If not set, Simkl uses its default permissions.</summary>
        public IList<SimklCustomListAccessRight>? Permissions { get; set; }
    }
}
