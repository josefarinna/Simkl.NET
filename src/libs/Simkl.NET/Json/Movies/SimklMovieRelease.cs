using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A release of a movie in a country.</summary>
    public record class SimklMovieRelease
    {
        /// <summary>The type of the release.</summary>
        public SimklReleaseType? Type { get; set; }

        /// <summary>The release day, at midnight UTC.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? ReleaseDate { get; set; }
    }
}
