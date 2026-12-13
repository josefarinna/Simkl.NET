namespace SimklNET
{
    /// <summary>A collection of Simkl headers.</summary>
    public interface ISimklPagedResponseHeaders
    {
        /// <summary>The Simkl "X-Pagination-Page-Count" header.</summary>
        uint? PageCount { get; }

        /// <summary>The Simkl "X-Pagination-Item-Count" header.</summary>
        uint? ItemCount { get; }
    }
}
