namespace SimklNET
{
    /// <summary>
    /// The file name, which Simkl recognizes as a movie, TV show or episode.
    /// <para>Use it for single files a player opens, not to scan whole libraries: that is throttled by Simkl.</para>
    /// </summary>
    public record class SimklSearchFilePost
    {
        /// <summary>The file name or path, like <c>Dexter.S01E02.720p.HDTV.mkv</c>. Required.</summary>
        public string? File { get; set; }

        /// <summary>The part of a multi-part file (1-based). Simkl's default is 1.</summary>
        public uint? Part { get; set; }

        /// <summary>The hash of the file.</summary>
        public string? Hash { get; set; }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(File))
                throw new SimklPostValidationException(nameof(File), "the file name must be set");

            if (Part == 0)
                throw new SimklPostValidationException(nameof(Part), "the part must be at least 1");
        }
    }
}
