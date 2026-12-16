namespace SimklNET
{
    /// <summary>A TVDB season of an anime, which is added to or removed from a custom list.</summary>
    public record class SimklCustomListSeasonPost
    {
        /// <summary>The TVDB season number.</summary>
        public uint? Number { get; set; }
    }
}
