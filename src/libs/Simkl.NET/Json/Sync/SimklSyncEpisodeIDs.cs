using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The IDs of an episode.</summary>
    public record class SimklSyncEpisodeIDs
    {
        /// <summary>The TVDB episode ID.</summary>
        [JsonPropertyName("tvdb_id")]
        public uint? TVDBID { get; set; }
    }
}
