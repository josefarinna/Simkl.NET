namespace SimklNET
{
    /// <summary>Determines the role of the user in a custom list.</summary>
    [SimklEnum]
    public enum SimklCustomListRole
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>The user owns the list.</summary>
        Owner,

        /// <summary>The user collaborates on the list.</summary>
        Collaborator,

        /// <summary>The user follows the list.</summary>
        Follower
    }
}
