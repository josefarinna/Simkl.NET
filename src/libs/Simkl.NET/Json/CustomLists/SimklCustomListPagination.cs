namespace SimklNET
{
    /// <summary>The page of the titles or lists of a custom list response.</summary>
    public record class SimklCustomListPagination
    {
        /// <summary>The page number.</summary>
        public uint? Page { get; set; }

        /// <summary>The number of entries per page.</summary>
        public uint? Limit { get; set; }

        /// <summary>The total number of entries.</summary>
        public uint? TotalItems { get; set; }

        /// <summary>The total number of pages.</summary>
        public uint? TotalPages { get; set; }
    }
}
