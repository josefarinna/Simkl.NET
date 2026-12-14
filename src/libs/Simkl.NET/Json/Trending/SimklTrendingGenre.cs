namespace SimklNET
{
    /// <summary>A genre with a trending list of this month.</summary>
    public record class SimklTrendingGenre
    {
        /// <summary>The display name, like <c>Science Fiction</c>.</summary>
        public string? Name { get; set; }

        /// <summary>The slug, which identifies the trending list of the genre, like <c>science-fiction</c>.</summary>
        public string? Slug { get; set; }

        /// <summary>The number of items in the trending list of the genre, up to 500.</summary>
        public uint? Count { get; set; }
    }
}
