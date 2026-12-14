namespace SimklNET
{
    /// <summary>Determines whether an episode is a finale. Simkl sends the numeric value.</summary>
    [SimklEnum(SupportNumberDeserialization = true)]
    public enum SimklFinaleType
    {
        /// <summary>An invalid finale type.</summary>
        Unspecified = 0,

        /// <summary>A mid-season finale.</summary>
        [SimklEnumMember(DisplayName = "Mid-Season Finale")]
        MidSeasonFinale = 1,

        /// <summary>A season finale.</summary>
        SeasonFinale = 2,

        /// <summary>A series finale.</summary>
        SeriesFinale = 3
    }
}
