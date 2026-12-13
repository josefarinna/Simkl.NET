namespace SimklNET
{
    /// <summary>A personal memo of the user for an item.</summary>
    public record class SimklMemo
    {
        /// <summary>The memo text. An empty text clears the memo. At most 5 line breaks, and at most 2 in a row.</summary>
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets, whether only the user can see the memo.
        /// <para>In a request, leave it null to keep the current privacy (a new memo is public).</para>
        /// </summary>
        public bool? IsPrivate { get; set; }
    }
}
