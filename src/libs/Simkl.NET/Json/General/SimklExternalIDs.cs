using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// The entries of other sites, which each hold a part of a Simkl title, like a revival that TMDB lists as its own show,
    /// or anime specials that MyAnimeList lists as their own entry. A site is <see langword="null" />, if it has no such entries.
    /// </summary>
    /// <remarks>See also <a href="https://api.simkl.org/conventions/standard-media-objects#ext-ids">"Parts of a title listed on their own"</a>.</remarks>
    public record class SimklExternalIDs
    {
        /// <summary>
        /// The TMDB TV shows. The TMDB season and episode numbers of an episode are those of the show, which lists it here,
        /// or else of the show in <see cref="SimklIDs.TMDB" />.
        /// </summary>
        [JsonPropertyName("tmdb")]
        public IReadOnlyList<SimklExternalTitlePart>? TMDB { get; set; }

        /// <summary>The MyAnimeList entries. Only set for anime.</summary>
        [JsonPropertyName("mal")]
        public IReadOnlyList<SimklExternalTitlePart>? MAL { get; set; }
    }
}
