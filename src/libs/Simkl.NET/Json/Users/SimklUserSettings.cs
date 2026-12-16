namespace SimklNET
{
    /// <summary>The profile, account and preferences of the authorized user.</summary>
    public record class SimklUserSettings
    {
        /// <summary>The public profile.</summary>
        public SimklUserProfile? User { get; set; }

        /// <summary>The account.</summary>
        public SimklUserAccount? Account { get; set; }

        /// <summary>The preferences, which apps should follow.</summary>
        public SimklUserPreferences? Preferences { get; set; }
    }
}
