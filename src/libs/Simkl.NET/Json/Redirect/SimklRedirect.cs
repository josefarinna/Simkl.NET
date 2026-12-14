namespace SimklNET
{
    /// <summary>
    /// The target of a Simkl redirect, read from the <c>Location</c> header of the response.
    /// <para>
    /// The Simkl ID, the type, the season and the episode are parsed from the URL, if it is a page of an item on simkl.com
    /// (e.g. <c>https://simkl.com/tv/17465/game-of-thrones/season-1/episode-3/</c>).
    /// </para>
    /// </summary>
    public record class SimklRedirect
    {
        /// <summary>
        /// The URL, to which Simkl redirects.
        /// <para>
        /// If Simkl doesn't find the item, it redirects to its home page (<c>https://simkl.com</c>) or, with a title, to its search page.
        /// </para>
        /// </summary>
        public string? Url { get; set; }

        /// <summary>The Simkl ID of the item. Not set, if Simkl didn't redirect to the page of an item.</summary>
        public uint? SimklID { get; set; }

        /// <summary>The media type of the item. Not set, if Simkl didn't redirect to the page of an item.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The season number, if Simkl redirected to the page of an episode.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number, if Simkl redirected to the page of an episode.</summary>
        public uint? Episode { get; set; }
    }
}
