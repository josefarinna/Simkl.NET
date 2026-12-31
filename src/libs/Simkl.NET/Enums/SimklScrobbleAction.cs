namespace SimklNET
{
    /// <summary>Determines what a scrobble request did.</summary>
    [SimklEnum]
    public enum SimklScrobbleAction
    {
        /// <summary>An invalid action.</summary>
        Unspecified,

        /// <summary>The playback started or resumed: the item is shown as "watching now".</summary>
        Start,

        /// <summary>The playback was saved as a paused playback session, which can be resumed.</summary>
        Pause,

        /// <summary>The item was marked as watched.</summary>
        Scrobble,

        /// <summary>The item was checked in: Simkl marks it as watched, when its runtime has passed.</summary>
        Checkin,

        /// <summary>The check-in, the running or the paused playback of the item was removed, without marking it as watched.</summary>
        Cancel
    }
}
