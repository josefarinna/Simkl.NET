namespace SimklNET
{
    /// <summary>The dashboard settings of a user.</summary>
    public record class SimklUserDashboardSettings
    {
        /// <summary>The settings of the "My List" dashboard.</summary>
        public SimklUserMyListSettings? MyList { get; set; }
    }
}
