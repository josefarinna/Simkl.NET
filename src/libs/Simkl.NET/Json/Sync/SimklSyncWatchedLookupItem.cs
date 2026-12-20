using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// An item, whose watched status is looked up. Set one or more IDs, or the title and year as a fallback.
    /// <para>For an episode, also set <see cref="Season" /> and <see cref="Episode" />.</para>
    /// </summary>
    public record class SimklSyncWatchedLookupItem
    {
        /// <summary>The title. Used with <see cref="Year" />, if no ID is set.</summary>
        public string? Title { get; set; }

        /// <summary>The release year. Used with <see cref="Title" />, if no ID is set.</summary>
        public int? Year { get; set; }

        /// <summary>
        /// The IDs of the item. Simkl uses the first ID that it can resolve.
        /// See also <seealso cref="SimklIDs" />.
        /// </summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The item type. Optional, but helps when the same ID could match several types.</summary>
        public SimklItemType? Type { get; set; }

        /// <summary>The season number, for an episode lookup.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number, for an episode lookup.</summary>
        public uint? Episode { get; set; }
    }
}
