using System.Text.Json;

namespace SimklNET
{
    /// <summary>An item, whose watch date was refused.</summary>
    public record class SimklSyncEditDatesError
    {
        /// <summary>The item, as it was sent.</summary>
        public JsonElement? Request { get; set; }

        /// <summary>The reason.</summary>
        public SimklSyncEditDatesErrorDetails? Error { get; set; }
    }
}
