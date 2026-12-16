using System.Globalization;

namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("users/settings", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class UserSettingsGetRequest
    {
    }

    [SimklGetRequest("users/{userID:uint!!}/stats", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class UserStatsGetRequest
    {
        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.User;

        internal override string ObjectID => UserID.ToString(CultureInfo.InvariantCulture);
    }

    // Without the image query, Simkl answers with JSON instead of redirecting to the image.
    [SimklGetRequest("users/recently-watched-background/{userID:uint!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class UserRecentlyWatchedGetRequest
    {
        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.User;

        internal override string ObjectID => UserID.ToString(CultureInfo.InvariantCulture);
    }
}
