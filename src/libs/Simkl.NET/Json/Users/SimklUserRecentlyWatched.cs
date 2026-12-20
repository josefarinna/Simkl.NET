using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The title, which a user watched last, as shown in the background of the profile.</summary>
    public record class SimklUserRecentlyWatched
    {
        /// <summary>The Simkl ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The URL of the title on simkl.com.</summary>
        public string? Url { get; set; }

        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The path of the poster image on the Simkl image server, like <c>17/17465abc</c>: the image is <c>https://simkl.net/posters/{Poster}_0.jpg</c>.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server: the image is <c>https://simkl.net/fanart/{Fanart}_0.jpg</c>.</summary>
        public string? Fanart { get; set; }
    }
}
