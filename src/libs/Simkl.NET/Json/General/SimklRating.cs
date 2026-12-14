namespace SimklNET
{
    /// <summary>The average rating of an item on a site.</summary>
    public record class SimklRating
    {
        /// <summary>The average rating, from 1 to 10.</summary>
        public float? Rating { get; set; }

        /// <summary>The number of votes.</summary>
        public uint? Votes { get; set; }
    }
}
