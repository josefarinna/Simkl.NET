namespace SimklNET
{
    /// <summary>An animation studio.</summary>
    public record class SimklStudio
    {
        /// <summary>The Simkl ID of the studio.</summary>
        public uint? ID { get; set; }

        /// <summary>The name of the studio.</summary>
        public string? Name { get; set; }
    }
}
