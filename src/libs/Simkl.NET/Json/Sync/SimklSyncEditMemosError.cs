using System.Text.Json;

namespace SimklNET
{
    /// <summary>An item, whose memo was refused.</summary>
    public record class SimklSyncEditMemosError
    {
        /// <summary>The item, as it was sent.</summary>
        public JsonElement? Request { get; set; }

        /// <summary>The reason.</summary>
        public SimklSyncEditMemosErrorDetails? Error { get; set; }
    }
}
