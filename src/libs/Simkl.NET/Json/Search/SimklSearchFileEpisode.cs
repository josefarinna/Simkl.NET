using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The episode, which Simkl recognized in a file name.</summary>
    public record class SimklSearchFileEpisode
    {
        /// <summary>The episode title.</summary>
        public string? Title { get; set; }

        /// <summary>The season number. Anime use season 1.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number.</summary>
        [JsonPropertyName("episode")]
        public uint? Number { get; set; }

        /// <summary>Whether the file is one part of a multi-part episode.</summary>
        public bool? Multipart { get; set; }

        /// <summary>The IDs: only <see cref="SimklIDs.Simkl" />.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
