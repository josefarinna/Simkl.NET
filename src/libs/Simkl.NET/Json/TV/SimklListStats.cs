namespace SimklNET
{
    /// <summary>The number of users, who have a title in each of their lists. The numbers can be up to 2 days old.</summary>
    public record class SimklListStats
    {
        /// <summary>The number of users who are watching the title.</summary>
        public uint? Watching { get; set; }

        /// <summary>The number of users who plan to watch the title.</summary>
        public uint? PlanToWatch { get; set; }

        /// <summary>The number of users who completed the title. <see langword="null" />, while the title is airing or has not premiered yet.</summary>
        public uint? Completed { get; set; }

        /// <summary>The number of users who put the title on hold.</summary>
        public uint? Hold { get; set; }

        /// <summary>The number of users who dropped the title.</summary>
        public uint? Dropped { get; set; }

        /// <summary>The sum of the other numbers.</summary>
        public uint? Total { get; set; }
    }
}
