﻿namespace SimklNET
{
    /// <summary>
    /// Exception, that will be thrown, if there is a conflict on the server.
    /// For example, if a resource, e.g. a comment, already exists, if a scrobble was already stopped in the last hour,
    /// or if a canceled item has nothing to cancel.
    /// </summary>
    public sealed partial class SimklApiConflictException : SimklApiException
    {
        /// <summary>
        /// When the item was marked as watched. Only set, if a scrobble was already stopped in the last hour.
        /// <para>Simkl recommends to treat it as "already watched recently", not as an error.</para>
        /// </summary>
        public DateTime? WatchedAt { get; }

        /// <summary>When the protection against a duplicate scrobble ends. Only set, if a scrobble was already stopped in the last hour.</summary>
        public DateTime? ExpiresAt { get; }
    }
}
