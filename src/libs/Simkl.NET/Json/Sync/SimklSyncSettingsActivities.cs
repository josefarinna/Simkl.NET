namespace SimklNET
{
    /// <summary>The last change of the user's account settings.</summary>
    public record class SimklSyncSettingsActivities
    {
        /// <summary>The last change of any account setting.</summary>
        public DateTime? All { get; set; }
    }
}
