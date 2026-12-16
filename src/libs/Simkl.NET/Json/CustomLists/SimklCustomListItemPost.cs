using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A title, which is added to or removed from a custom list or the favorites.</summary>
    public record class SimklCustomListItemPost
    {
        /// <summary>The IDs. Pass as many as you have: <see cref="SimklIDs.Simkl" /> is the most reliable. Required, if <see cref="Title" /> is not set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The title. Required, if <see cref="IDs" /> are not set.</summary>
        public string? Title { get; set; }

        /// <summary>The release year, which narrows the <see cref="Title" />.</summary>
        public int? Year { get; set; }

        /// <summary>The position in the list (1-based). A position past the end moves the title to the end. Only used when adding.</summary>
        public uint? UserPosition { get; set; }

        /// <summary>The TVDB season of the anime, for anime split into seasons. Only used for anime.</summary>
        public uint? Season { get; set; }

        /// <summary>Up to 100 TVDB seasons of the anime. Only used for anime.</summary>
        public IList<SimklCustomListSeasonPost>? Seasons { get; set; }

        /// <summary>The notes of the title in the list. Only used when adding.</summary>
        public SimklCustomListItemNote? Note { get; set; }

        /// <summary>Gets, whether an ID or the title is set, which Simkl needs to find the title.</summary>
        internal bool HasItemIdentifier
            => !string.IsNullOrWhiteSpace(Title) || IDs is { } ids && (ids.Simkl > 0 || ids.SimklID > 0
            || !string.IsNullOrWhiteSpace(ids.IMDB) || !string.IsNullOrWhiteSpace(ids.TMDB) || !string.IsNullOrWhiteSpace(ids.TVDB)
            || !string.IsNullOrWhiteSpace(ids.MAL) || !string.IsNullOrWhiteSpace(ids.AniDB) || !string.IsNullOrWhiteSpace(ids.AniList)
            || !string.IsNullOrWhiteSpace(ids.Kitsu) || !string.IsNullOrWhiteSpace(ids.Slug));
    }
}
