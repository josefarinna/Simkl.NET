#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace SimklNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(SimklCustomList))]
    [JsonSerializable(typeof(SimklCustomListCollaborator))]
    [JsonSerializable(typeof(SimklCustomListCollaboratorPost))]
    [JsonSerializable(typeof(SimklCustomListCollectionInfo))]
    [JsonSerializable(typeof(SimklCustomListCollectionEntry))]
    [JsonSerializable(typeof(SimklCustomListCounts))]
    [JsonSerializable(typeof(SimklCustomListDescription))]
    [JsonSerializable(typeof(SimklCustomListItem))]
    [JsonSerializable(typeof(SimklCustomListItemNote))]
    [JsonSerializable(typeof(SimklCustomListItemPost))]
    [JsonSerializable(typeof(SimklCustomListItemsPost))]
    [JsonSerializable(typeof(SimklCustomListItemsResponse))]
    [JsonSerializable(typeof(SimklCustomListPagination))]
    [JsonSerializable(typeof(SimklCustomListPost))]
    [JsonSerializable(typeof(SimklCustomLists))]
    [JsonSerializable(typeof(SimklCustomListSeasonPost))]
    [JsonSerializable(typeof(SimklCustomListSummary))]
    [JsonSerializable(typeof(SimklCustomListTopItem))]
    [JsonSerializable(typeof(SimklCustomListUser))]
    [JsonSerializable(typeof(SimklCustomListWrongTypeItem))]
    [JsonSerializable(typeof(SimklFavoriteLists))]
    [JsonSerializable(typeof(IReadOnlyList<SimklCustomList>))]
    [JsonSerializable(typeof(IList<SimklCustomList>))]
    [JsonSerializable(typeof(IReadOnlyList<SimklCustomListItem>))]
    [JsonSerializable(typeof(IList<SimklCustomListItem>))]
    internal sealed partial class CustomListJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
