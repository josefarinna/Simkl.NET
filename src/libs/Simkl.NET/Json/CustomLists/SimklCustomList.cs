using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// A custom list of a Simkl user.
    /// <para>
    /// <see cref="Tags" />, <see cref="PrivateTags" />, <see cref="Note" />, <see cref="Collaborators" /> and <see cref="Collection" /> are only set
    /// for a single list; <see cref="Pagination" /> and <see cref="Items" /> only by <see cref="SimklCustomListsModule.GetListAsync" />;
    /// <see cref="Role" />, <see cref="Pinned" /> and <see cref="Permissions" /> only by <see cref="SimklCustomListsModule.GetUserListsAsync" />.
    /// </para>
    /// </summary>
    public record class SimklCustomList
    {
        /// <summary>The list ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The name.</summary>
        public string? Name { get; set; }

        /// <summary>The slug of the name.</summary>
        public string? Slug { get; set; }

        /// <summary>The description.</summary>
        public SimklCustomListDescription? Description { get; set; }

        /// <summary>The type of the titles.</summary>
        public SimklCustomListMediaType? MediaType { get; set; }

        /// <summary>The list type.</summary>
        public SimklCustomListType? Type { get; set; }

        /// <summary>Who can see the list.</summary>
        public SimklCustomListPrivacy? Privacy { get; set; }

        /// <summary>Whether the titles are shown with their numbers.</summary>
        public bool? DisplayNumber { get; set; }

        /// <summary>The owner.</summary>
        public SimklCustomListUser? User { get; set; }

        /// <summary>The counts of titles, likes, followers, comments and collaborators.</summary>
        public SimklCustomListCounts? Counts { get; set; }

        /// <summary>Up to 5 titles as a preview. Only set by <see cref="SimklCustomListsModule.GetUserListsAsync" />.</summary>
        public IReadOnlyList<SimklCustomListTopItem>? TopItems { get; set; }

        /// <summary>The default sort of the titles: the sort token, like <c>rank</c> or <c>position</c>, and the direction (<c>asc</c> or <c>desc</c>).</summary>
        public IReadOnlyList<string>? Sort { get; set; }

        /// <summary>The last change, in UTC.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>The creation time, in UTC.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>The public tags.</summary>
        public IReadOnlyList<string>? Tags { get; set; }

        /// <summary>The private tags of the owner.</summary>
        public IReadOnlyList<string>? PrivateTags { get; set; }

        /// <summary>The private note of the owner.</summary>
        public string? Note { get; set; }

        /// <summary>The collaborators.</summary>
        public IReadOnlyList<SimklCustomListCollaborator>? Collaborators { get; set; }

        /// <summary>The collection of the list, if it belongs to one.</summary>
        public SimklCustomListCollectionInfo? Collection { get; set; }

        /// <summary>The role of the user in the list.</summary>
        public SimklCustomListRole? Role { get; set; }

        /// <summary>Whether the list is pinned. Only set for the lists of the authorized user.</summary>
        public bool? Pinned { get; set; }

        /// <summary>What the authorized user can change in the list. Only set for the lists of the authorized user.</summary>
        public IReadOnlyList<SimklCustomListAccessRight>? Permissions { get; set; }

        /// <summary>The page of the <see cref="Items" />.</summary>
        public SimklCustomListPagination? Pagination { get; set; }

        /// <summary>The titles of the page.</summary>
        public IReadOnlyList<SimklCustomListItem>? Items { get; set; }
    }
}
