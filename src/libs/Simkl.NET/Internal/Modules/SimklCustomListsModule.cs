namespace SimklNET
{
    public sealed partial class SimklCustomListsModule
    {
        private readonly SimklContext _context;

        internal SimklCustomListsModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string ExtendedInfoFull = "full";
        private const string TrueValue = "true";
        private const string YesValue = "yes";

        private Task<SimklResponse<SimklCustomList>> GetListImplAsync(uint listID, string? sort, SimklSortDirection? direction, bool? extendedInfo,
            uint? page, uint? limit, CancellationToken cancellationToken)
        {
            var request = new CustomListGetRequest
            {
                ListID = listID,
                Limit = limit,
                Page = page,
                Sort = sort,
                Direction = direction,
                Extended = extendedInfo == true ? ExtendedInfoFull : null
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomList>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklCustomLists>> GetUserListsImplAsync(uint userID, SimklCustomListsSortOrder? sort, SimklSortDirection? direction,
            bool? followed, bool? collaborations, uint? page, uint? limit, CancellationToken cancellationToken)
        {
            var request = new CustomListsUserGetRequest
            {
                UserID = userID,
                Limit = limit,
                Page = page,
                Sort = sort,
                Direction = direction,
                Followed = followed == true ? TrueValue : null,
                Collaborations = collaborations == true ? TrueValue : null
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomLists>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklCustomList>> CreateListImplAsync(SimklCustomListPost listPost, CancellationToken cancellationToken)
        {
            if (listPost != null)
            {
                if (string.IsNullOrWhiteSpace(listPost.Name))
                    throw new SimklPostValidationException(nameof(SimklCustomListPost.Name), "the name must be set to create a list");

                if (listPost.MediaType is not (SimklCustomListMediaType.Movies or SimklCustomListMediaType.TV or SimklCustomListMediaType.Anime))
                    throw new SimklPostValidationException(nameof(SimklCustomListPost.MediaType), "the media type must be movies, TV or anime to create a list");
            }

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomList>(_context,
                new CustomListCreatePostRequest { SimklCustomListPost = listPost! }, cancellationToken);
        }

        private Task<SimklResponse<SimklCustomList>> UpdateListImplAsync(uint listID, SimklCustomListPost listPost, CancellationToken cancellationToken)
        {
            if (listPost?.MediaType != null)
                throw new SimklPostValidationException(nameof(SimklCustomListPost.MediaType), "the media type of a list can't be changed");

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomList>(_context,
                new CustomListUpdatePostRequest { ListID = listID, SimklCustomListPost = listPost! }, cancellationToken);
        }

        private Task<SimklResponse> DeleteListImplAsync(uint listID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new CustomListDeleteRequest { ListID = listID }, cancellationToken);

        private Task<SimklResponse<SimklCustomListItemsResponse>> AddItemsImplAsync(uint listID, SimklCustomListItemsPost itemsPost, bool? allowReorder,
            CancellationToken cancellationToken)
        {
            var request = new CustomListItemsAddPostRequest
            {
                ListID = listID,
                SimklCustomListItemsPost = itemsPost,
                AllowReorder = allowReorder == true ? YesValue : null
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomListItemsResponse>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklCustomListItemsResponse>> RemoveItemsImplAsync(uint listID, SimklCustomListItemsPost itemsPost,
            CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomListItemsResponse>(_context,
                new CustomListItemsRemovePostRequest { ListID = listID, SimklCustomListItemsPost = itemsPost }, cancellationToken);

        private Task<SimklResponse<SimklCustomListItemsResponse>> AddFavoritesImplAsync(SimklCustomListItemsPost itemsPost, bool? allowReorder,
            CancellationToken cancellationToken)
        {
            var request = new FavoritesAddPostRequest
            {
                SimklCustomListItemsPost = itemsPost,
                AllowReorder = allowReorder == true ? YesValue : null
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomListItemsResponse>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklCustomListItemsResponse>> RemoveFavoritesImplAsync(SimklCustomListItemsPost itemsPost,
            CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklCustomListItemsResponse>(_context,
                new FavoritesRemovePostRequest { SimklCustomListItemsPost = itemsPost }, cancellationToken);
    }
}
