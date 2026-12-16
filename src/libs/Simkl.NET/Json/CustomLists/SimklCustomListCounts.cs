namespace SimklNET
{
    /// <summary>The counts of a custom list.</summary>
    public record class SimklCustomListCounts
    {
        /// <summary>The number of titles.</summary>
        public uint? Items { get; set; }

        /// <summary>The number of likes.</summary>
        public uint? Likes { get; set; }

        /// <summary>The number of followers.</summary>
        public uint? Followers { get; set; }

        /// <summary>The number of comments.</summary>
        public uint? Comments { get; set; }

        /// <summary>The number of collaborators.</summary>
        public uint? Collaborators { get; set; }
    }
}
