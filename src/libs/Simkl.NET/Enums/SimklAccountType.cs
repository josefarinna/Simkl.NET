namespace SimklNET
{
    /// <summary>Determines the plan of a Simkl account.</summary>
    [SimklEnum]
    public enum SimklAccountType
    {
        /// <summary>An invalid account type.</summary>
        Unspecified,

        /// <summary>A free account.</summary>
        Free,

        /// <summary>A PRO account.</summary>
        [SimklEnumMember(DisplayName = "PRO")]
        Pro,

        /// <summary>A VIP account.</summary>
        [SimklEnumMember(DisplayName = "VIP")]
        VIP
    }
}
