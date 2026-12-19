namespace SimklNET
{
    /// <summary>
    /// Represents the payload of a scrobble: a movie, or an episode of a TV show or an anime, with the playback progress.
    /// <para>
    /// Set exactly one of <see cref="Movie" />, <see cref="Show" /> and <see cref="Anime" />, with its IDs or its title.
    /// Send every ID you have: Simkl resolves them, so there is no need to search first.
    /// </para>
    /// </summary>
    public record class SimklScrobblePost
    {
        /// <summary>
        /// The playback progress in percent (0-100), with at most 2 decimals.
        /// <para>Required to start, pause and stop. A check-in ignores it, because Simkl computes the progress from the runtime.</para>
        /// </summary>
        public float? Progress { get; set; }

        /// <summary>The movie.</summary>
        public SimklMovie? Movie { get; set; }

        /// <summary>The TV show of the <see cref="Episode" />. Anime can be sent as show too, e.g. with TMDB or TVDB IDs.</summary>
        public SimklShow? Show { get; set; }

        /// <summary>The anime. Without an <see cref="Episode" />, it is an anime movie or OVA.</summary>
        public SimklShow? Anime { get; set; }

        /// <summary>The episode. Required for a <see cref="Show" />, optional for an <see cref="Anime" /> and not allowed for a <see cref="Movie" />.</summary>
        public SimklScrobbleEpisode? Episode { get; set; }

        /// <summary>Validates the post data.</summary>
        /// <exception cref="SimklPostValidationException">Thrown, if the post data is not valid.</exception>
        public void Validate()
        {
            int itemCount = (Movie != null ? 1 : 0) + (Show != null ? 1 : 0) + (Anime != null ? 1 : 0);

            if (itemCount != 1)
                throw new SimklPostValidationException(nameof(SimklScrobblePost), "exactly one of movie, show and anime must be set");

            if (Progress is < 0 or > 100 || (Progress.HasValue && float.IsNaN(Progress.Value)))
                throw new SimklPostValidationException(nameof(Progress), "progress must be between 0 and 100");

            ValidateMediaItem();

            if (Episode != null)
                ValidateEpisode(Episode);
        }

        private void ValidateMediaItem()
        {
            if (Movie != null)
            {
                if (Episode != null)
                    throw new SimklPostValidationException(nameof(Episode), "a movie has no episode");

                ValidateItem(nameof(Movie), Movie.Title, Movie.IDs);
            }
            else if (Show != null)
            {
                if (Episode == null)
                    throw new SimklPostValidationException(nameof(Episode), "the episode of the show must be set");

                ValidateItem(nameof(Show), Show.Title, Show.IDs);
            }
            else
            {
                ValidateItem(nameof(Anime), Anime!.Title, Anime.IDs);
            }
        }

        private static void ValidateItem(string name, string? title, SimklIDs? ids)
        {
            if (string.IsNullOrWhiteSpace(title) && ids == null)
                throw new SimklPostValidationException(name, $"the IDs or the title of the {name.ToLowerInvariant()} must be set");
        }

        private static void ValidateEpisode(SimklScrobbleEpisode episode)
        {
            if (episode.Season < 0)
                throw new SimklPostValidationException(nameof(SimklScrobbleEpisode.Season), "the season must not be negative");

            if (episode.Number < 1)
                throw new SimklPostValidationException(nameof(SimklScrobbleEpisode.Number), "the episode number must be at least 1");

            if (episode.Number == null && episode.IDs == null)
                throw new SimklPostValidationException(nameof(Episode), "the number or the IDs of the episode must be set");
        }
    }
}
