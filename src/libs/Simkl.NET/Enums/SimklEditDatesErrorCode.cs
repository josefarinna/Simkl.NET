namespace SimklNET
{
    /// <summary>Determines why a watch date could not be edited.</summary>
    [SimklEnum]
    public enum SimklEditDatesErrorCode
    {
        /// <summary>An unknown error.</summary>
        Unspecified,

        /// <summary>The item is not completed.</summary>
        NotCompleted,

        /// <summary>The date is too close to the previous watch.</summary>
        TooSoon,

        /// <summary>The date is before the original watch.</summary>
        BeforeOriginal
    }
}
