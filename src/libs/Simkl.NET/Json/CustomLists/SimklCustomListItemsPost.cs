namespace SimklNET
{
    /// <summary>
    /// The titles, which are added to or removed from a custom list or the favorites: up to 1000 movies, TV shows and anime in total.
    /// <para>An anime posted in <see cref="Shows" /> stays an anime.</para>
    /// </summary>
    public record class SimklCustomListItemsPost
    {
        private const int MaxItems = 1000;
        private const int MaxSeasons = 100;

        /// <summary>The movies.</summary>
        public IList<SimklCustomListItemPost>? Movies { get; set; }

        /// <summary>The TV shows.</summary>
        public IList<SimklCustomListItemPost>? Shows { get; set; }

        /// <summary>The anime.</summary>
        public IList<SimklCustomListItemPost>? Anime { get; set; }

        internal void Validate()
        {
            IEnumerable<SimklCustomListItemPost?> items = (Movies ?? []).Concat(Shows ?? []).Concat(Anime ?? []);
            int count = 0;

            foreach (SimklCustomListItemPost? item in items)
            {
                if (item == null || !item.HasItemIdentifier)
                    throw new SimklPostValidationException(nameof(SimklCustomListItemsPost), "every title must have an ID or the title");

                if (item.Seasons?.Count > MaxSeasons)
                    throw new SimklPostValidationException(nameof(SimklCustomListItemPost.Seasons), "a title has at most 100 seasons");

                count++;
            }

            if (count == 0)
                throw new SimklPostValidationException(nameof(SimklCustomListItemsPost), "at least one movie, show or anime must be set");

            if (count > MaxItems)
                throw new SimklPostValidationException(nameof(SimklCustomListItemsPost), "at most 1000 titles can be posted at once");
        }
    }
}
