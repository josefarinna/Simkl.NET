namespace SimklNET
{
    /// <summary>A page of the custom lists of a user.</summary>
    public record class SimklCustomLists
    {
        /// <summary>The page of the <see cref="Lists" />.</summary>
        public SimklCustomListPagination? Pagination { get; set; }

        /// <summary>The applied sort: the sort token and the direction (<c>asc</c> or <c>desc</c>).</summary>
        public IReadOnlyList<string>? Sort { get; set; }

        /// <summary>The lists of the page.</summary>
        public IReadOnlyList<SimklCustomList>? Lists { get; set; }
    }
}
