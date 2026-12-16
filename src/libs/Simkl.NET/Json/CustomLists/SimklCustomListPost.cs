namespace SimklNET
{
    /// <summary>
    /// The settings of a custom list, which is created or edited.
    /// <para>
    /// To create a list, <see cref="Name" /> and <see cref="MediaType" /> are required. To edit a list, set only the settings to change:
    /// the others are kept, and <see cref="MediaType" /> can't be changed. <see cref="Tags" />, <see cref="PrivateTags" /> and
    /// <see cref="Collaborators" /> replace the whole set.
    /// </para>
    /// </summary>
    public record class SimklCustomListPost
    {
        private const int MaxNameLength = 255;
        private const int MaxShortDescriptionLength = 140;
        private const int MaxTags = 20;
        private const int MaxTagLength = 100;
        private const int MaxCollaborators = 10;
        private const int MaxSortTokens = 2;

        /// <summary>The name, up to 255 characters. Required to create a list.</summary>
        public string? Name { get; set; }

        /// <summary>The type of the titles: <see cref="SimklCustomListMediaType.Movies" />, <see cref="SimklCustomListMediaType.TV" /> or <see cref="SimklCustomListMediaType.Anime" />. Required to create a list.</summary>
        public SimklCustomListMediaType? MediaType { get; set; }

        /// <summary>Who can see the list. Simkl's default is <see cref="SimklCustomListPrivacy.Public" />.</summary>
        public SimklCustomListPrivacy? Privacy { get; set; }

        /// <summary>The description. An empty string clears a text.</summary>
        public SimklCustomListDescription? Description { get; set; }

        /// <summary>The private note of the owner. An empty string clears it.</summary>
        public string? Note { get; set; }

        /// <summary>Whether the titles are shown with their numbers.</summary>
        public bool? DisplayNumber { get; set; }

        /// <summary>
        /// The default sort of the titles: a sort token, like <c>position</c>, <c>rank</c> or <c>title</c>, and optionally the direction,
        /// <c>asc</c> (Simkl's default) or <c>desc</c>. Auto lists keep their sort.
        /// </summary>
        public IList<string>? Sort { get; set; }

        /// <summary>The public tags: up to 20 tags of up to 100 characters, without commas, quotes, <c>&lt;</c> and <c>&gt;</c>.</summary>
        public IList<string>? Tags { get; set; }

        /// <summary>The private tags of the owner, with the same rules as <see cref="Tags" />.</summary>
        public IList<string>? PrivateTags { get; set; }

        /// <summary>
        /// Up to 10 collaborators. A new collaborator must have VIP, and the owner must follow them.
        /// Favorite and recommendation lists have no collaborators.
        /// </summary>
        public IList<SimklCustomListCollaboratorPost>? Collaborators { get; set; }

        internal void Validate()
        {
            if (Name?.Length > MaxNameLength)
                throw new SimklPostValidationException(nameof(Name), "the name must have at most 255 characters");

            if (Description?.ShortDescription?.Length > MaxShortDescriptionLength)
                throw new SimklPostValidationException(nameof(Description), "the short description must have at most 140 characters");

            if (Sort != null && (Sort.Count is 0 or > MaxSortTokens || Sort.Any(string.IsNullOrWhiteSpace)))
                throw new SimklPostValidationException(nameof(Sort), "the sort must have a sort token and optionally a direction");

            ValidateTags(Tags, nameof(Tags));
            ValidateTags(PrivateTags, nameof(PrivateTags));

            if (Collaborators?.Count > MaxCollaborators)
                throw new SimklPostValidationException(nameof(Collaborators), "a list has at most 10 collaborators");

            if (Collaborators?.Any(collaborator => collaborator == null || collaborator.User == 0) == true)
                throw new SimklPostValidationException(nameof(Collaborators), "every collaborator must have a user ID");
        }

        private static void ValidateTags(IList<string>? tags, string propertyName)
        {
            if (tags == null)
                return;

            if (tags.Count > MaxTags)
                throw new SimklPostValidationException(propertyName, "a list has at most 20 tags");

            if (tags.Any(tag => string.IsNullOrWhiteSpace(tag) || tag.Length > MaxTagLength))
                throw new SimklPostValidationException(propertyName, "a tag must have between 1 and 100 characters");
        }
    }
}
