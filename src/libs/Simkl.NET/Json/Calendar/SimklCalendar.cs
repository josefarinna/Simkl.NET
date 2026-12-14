namespace SimklNET
{
    /// <summary>
    /// A calendar of airing episodes or movie releases.
    /// <para>Each title appears once in <see cref="Metadata" />, while <see cref="Calendar" /> can have many entries for it.</para>
    /// </summary>
    public record class SimklCalendar
    {
        /// <summary>The episodes or releases, sorted by date.</summary>
        public IReadOnlyList<SimklCalendarEntry>? Calendar { get; set; }

        /// <summary>The titles of the calendar, by their Simkl ID. See <see cref="SimklCalendarEntry.SimklID" />.</summary>
        public IReadOnlyDictionary<uint, SimklCatalogItem>? Metadata { get; set; }

        /// <summary>Gets the title of the given calendar entry.</summary>
        /// <param name="entry">An entry of <see cref="Calendar" />.</param>
        /// <returns>The title of the entry, or <see langword="null" /> if it is not in <see cref="Metadata" />.</returns>
        public SimklCatalogItem? GetItem(SimklCalendarEntry entry)
            => entry?.SimklID is uint simklID && Metadata != null && Metadata.TryGetValue(simklID, out SimklCatalogItem? item) ? item : null;
    }
}
