using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A franchise of a title: a Simkl list with all its titles.</summary>
    public record class SimklFranchise
    {
        /// <summary>The list ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The name, like <c>Breaking Bad Franchise (TV Shows)</c>.</summary>
        public string? Name { get; set; }

        /// <summary>The slug of the list URL.</summary>
        public string? Slug { get; set; }

        /// <summary>The description.</summary>
        public SimklCustomListDescription? Description { get; set; }

        /// <summary>The counts.</summary>
        public SimklCustomListCounts? Counts { get; set; }

        /// <summary>The first titles of the franchise.</summary>
        public IReadOnlyList<SimklRelatedItem>? TopItems { get; set; }

        /// <summary>The last change, in UTC.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>The creation date, in UTC.</summary>
        public DateTime? CreatedAt { get; set; }
    }
}
