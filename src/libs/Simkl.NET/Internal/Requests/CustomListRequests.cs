using System.Globalization;

namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("lists/{listID:uint!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListGetRequest
    {
        [SimklRequestQuery("sort")]
        internal string? Sort { get; set; }

        [SimklRequestQuery]
        internal SimklSortDirection? Direction { get; set; }

        [SimklRequestQuery("extended")]
        internal string? Extended { get; set; }

        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.CustomList;

        internal override string ObjectID => ListID.ToString(CultureInfo.InvariantCulture);
    }

    [SimklGetRequest("lists/user/{userID:uint!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListsUserGetRequest
    {
        [SimklRequestQuery]
        internal SimklCustomListsSortOrder? Sort { get; set; }

        [SimklRequestQuery]
        internal SimklSortDirection? Direction { get; set; }

        [SimklRequestQuery("followed")]
        internal string? Followed { get; set; }

        [SimklRequestQuery("collaborants")]
        internal string? Collaborations { get; set; }

        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.User;

        internal override string ObjectID => UserID.ToString(CultureInfo.InvariantCulture);
    }

    // -------------------------------------------------------
    // POST Requests
    // -------------------------------------------------------

    [SimklPostRequest("lists", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListCreatePostRequest
    {
        [SimklRequestPayload]
        internal required SimklCustomListPost SimklCustomListPost { get; set; }
    }

    // Simkl edits lists with POST, not with PUT or PATCH.
    [SimklPostRequest("lists/{listID:uint!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListUpdatePostRequest
    {
        [SimklRequestPayload]
        internal required SimklCustomListPost SimklCustomListPost { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.CustomList;

        internal override string ObjectID => ListID.ToString(CultureInfo.InvariantCulture);
    }

    [SimklPostRequest("lists/{listID:uint!!}/items", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListItemsAddPostRequest
    {
        [SimklRequestPayload]
        internal required SimklCustomListItemsPost SimklCustomListItemsPost { get; set; }

        [SimklRequestQuery("allow_reorder")]
        internal string? AllowReorder { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.CustomList;

        internal override string ObjectID => ListID.ToString(CultureInfo.InvariantCulture);
    }

    [SimklPostRequest("lists/{listID:uint!!}/items/remove", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListItemsRemovePostRequest
    {
        [SimklRequestPayload]
        internal required SimklCustomListItemsPost SimklCustomListItemsPost { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.CustomList;

        internal override string ObjectID => ListID.ToString(CultureInfo.InvariantCulture);
    }

    [SimklPostRequest("lists/favorites", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class FavoritesAddPostRequest
    {
        [SimklRequestPayload]
        internal required SimklCustomListItemsPost SimklCustomListItemsPost { get; set; }

        [SimklRequestQuery("allow_reorder")]
        internal string? AllowReorder { get; set; }
    }

    [SimklPostRequest("lists/favorites/remove", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class FavoritesRemovePostRequest
    {
        [SimklRequestPayload]
        internal required SimklCustomListItemsPost SimklCustomListItemsPost { get; set; }
    }

    // -------------------------------------------------------
    // DELETE Requests
    // -------------------------------------------------------

    [SimklDeleteRequest("lists/{listID:uint!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class CustomListDeleteRequest
    {
        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.CustomList;

        internal override string ObjectID => ListID.ToString(CultureInfo.InvariantCulture);
    }
}
