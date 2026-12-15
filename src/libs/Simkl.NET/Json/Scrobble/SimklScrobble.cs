using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The result of a scrobble request. One of <see cref="Movie" />, <see cref="Show" /> and <see cref="Anime" /> is set.</summary>
    public record class SimklScrobble
    {
        /// <summary>
        /// The ID of the playback event. <c>0</c> after a start.
        /// <para>After a stop, which saved a paused playback, it is the ID for <see cref="SimklPlaybackModule.RemoveSessionAsync(uint, CancellationToken)" />.</para>
        /// </summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>
        /// What the request did. A stop returns <see cref="SimklScrobbleAction.Scrobble" />, if the item was marked as watched,
        /// or <see cref="SimklScrobbleAction.Pause" />, if the progress was below the threshold.
        /// </summary>
        public SimklScrobbleAction? Action { get; set; }

        /// <summary>The playback progress in percent (0-100).</summary>
        public float? Progress { get; set; }

        /// <summary>The movie, as Simkl resolved it.</summary>
        public SimklMovie? Movie { get; set; }

        /// <summary>The TV show, as Simkl resolved it.</summary>
        public SimklShow? Show { get; set; }

        /// <summary>The anime, as Simkl resolved it.</summary>
        public SimklShow? Anime { get; set; }

        /// <summary>The episode.</summary>
        public SimklScrobbleEpisode? Episode { get; set; }

        /// <summary>
        /// The ID of the rewatch session. Only set, if rewatches were allowed and the item was marked as watched.
        /// <para>A running session returns its ID, even if it rejected the watch: check <see cref="RewatchStatus" /> instead.</para>
        /// </summary>
        [JsonPropertyName("rewatch_id")]
        public uint? RewatchID { get; set; }

        /// <summary>
        /// The result of the rewatch. Only set, if rewatches were allowed and the item was marked as watched.
        /// <para><see langword="null" /> also means, that the watch was not recorded.</para>
        /// </summary>
        public SimklRewatchStatus? RewatchStatus { get; set; }
    }
}
