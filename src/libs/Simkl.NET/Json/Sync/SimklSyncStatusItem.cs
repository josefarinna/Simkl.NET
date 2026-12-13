using System.Text.Json;

namespace SimklNET
{
    /// <summary>The result of a written item.</summary>
    public record class SimklSyncStatusItem
    {
        /// <summary>The item, as it was sent.</summary>
        public JsonElement? Request { get; set; }

        /// <summary>The resulting state of the item.</summary>
        public SimklSyncStatusResult? Response { get; set; }
    }
}
