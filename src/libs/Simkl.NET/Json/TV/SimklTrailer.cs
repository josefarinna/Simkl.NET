using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A trailer or another video of a title.</summary>
    public record class SimklTrailer
    {
        /// <summary>The name.</summary>
        public string? Name { get; set; }

        /// <summary>The YouTube video ID. It is not a URL.</summary>
        [JsonPropertyName("youtube")]
        public string? YouTubeID { get; set; }

        /// <summary>The vertical resolution, like <c>1080</c>.</summary>
        public uint? Size { get; set; }

        /// <summary>The type of the video. <see langword="null" />, if Simkl doesn't know it.</summary>
        public SimklTrailerType? Type { get; set; }
    }
}
