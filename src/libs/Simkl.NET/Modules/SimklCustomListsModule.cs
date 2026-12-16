namespace SimklNET
{
    /// <summary>
    /// Provides access to the custom lists of the users: reading, creating, editing and deleting lists, their titles and the favorites.
    /// <para>
    /// Custom lists are in beta and need a Simkl PRO or VIP account. The writes need the <see cref="SimklAccessScope.ReadWrite" /> scope:
    /// send them one at a time, at most one per second (a concurrent write fails with a <see cref="SimklApiBadRequestException" />,
    /// whose <see cref="SimklApiException.Error" /> is <c>rate_limit</c>). The limits of the owner's plan apply: a full list, too many lists or
    /// too many titles throw a <see cref="SimklApiForbiddenException" /> with <c>max_items</c>, <c>max_lists</c> or <c>max_items_total</c>.
    /// </para>
    /// <para>To sync the lists, check <see cref="SimklSyncCustomListsActivities" /> of <see cref="SimklSyncModule.GetActivitiesAsync" /> first.</para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/lists">Simkl API Documentation - Lists</see> section.</para>
    /// </summary>
    public sealed partial class SimklCustomListsModule
    {
        /// <summary>Gets a custom list with a page of its titles.</summary>
        /// <param name="listID">The list ID.</param>
        /// <param name="sort">
        /// The sort token of the titles, like <c>position</c>, <c>rank</c>, <c>title</c> or <c>user-rating</c>. If not set, the list's default sort is used.
        /// </param>
        /// <param name="direction">The sort direction. If <paramref name="sort" /> is set, Simkl's default is <see cref="SimklSortDirection.Descending" />.</param>
        /// <param name="extendedInfo">Whether the titles have their overview.</param>
        /// <param name="page">The page. Simkl's default is 1.</param>
        /// <param name="limit">The number of titles per page (1-500). Simkl's default is 50.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCustomList" />, its pagination and its titles.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="listID" /> is zero.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if the list doesn't exist.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails, e.g. with a <see cref="SimklApiForbiddenException" /> for a private list.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-list">Simkl API Documentation: Get a list</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomList>> GetListAsync(uint listID, string? sort = null, SimklSortDirection? direction = null,
            bool? extendedInfo = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
            => GetListImplAsync(listID, sort, direction, extendedInfo, page, limit, cancellationToken);

        /// <summary>
        /// Gets the custom lists of a user, without their titles.
        /// <para>The lists of the authorized user include its unlisted and private lists; other users only show their public lists.</para>
        /// </summary>
        /// <param name="userID">The user ID.</param>
        /// <param name="sort">The sort of the lists. Simkl's default is <see cref="SimklCustomListsSortOrder.Updated" />.</param>
        /// <param name="direction">The sort direction.</param>
        /// <param name="followed">Whether the lists, which the user follows, are returned instead.</param>
        /// <param name="collaborations">Whether the lists, on which the user collaborates, are returned instead. Only for the authorized user.</param>
        /// <param name="page">The page. Simkl's default is 1.</param>
        /// <param name="limit">The number of lists per page (1-500). Simkl's default is 50.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCustomLists" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="userID" /> is zero.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if the user doesn't exist.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-user-lists">Simkl API Documentation: Get the lists of a user</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomLists>> GetUserListsAsync(uint userID, SimklCustomListsSortOrder? sort = null, SimklSortDirection? direction = null,
            bool? followed = null, bool? collaborations = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
            => GetUserListsImplAsync(userID, sort, direction, followed, collaborations, page, limit, cancellationToken);

        /// <summary>Creates a custom list.</summary>
        /// <param name="listPost">The settings of the list. <see cref="SimklCustomListPost.Name" /> and <see cref="SimklCustomListPost.MediaType" /> are required.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the created <see cref="SimklCustomList" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="listPost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the name or the media type is missing, or a setting is invalid.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/create-list">Simkl API Documentation: Create a list</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomList>> CreateListAsync(SimklCustomListPost listPost, CancellationToken cancellationToken = default)
            => CreateListImplAsync(listPost, cancellationToken);

        /// <summary>Edits the settings of a custom list. The settings, which are not set, are kept.</summary>
        /// <param name="listID">The list ID.</param>
        /// <param name="listPost">The settings to change. <see cref="SimklCustomListPost.MediaType" /> can't be changed.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the edited <see cref="SimklCustomList" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="listID" /> is zero, or <paramref name="listPost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the media type is set, or a setting is invalid.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if the list doesn't exist.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope. A collaborator needs the permission of each setting.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/update-list">Simkl API Documentation: Update a list</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomList>> UpdateListAsync(uint listID, SimklCustomListPost listPost, CancellationToken cancellationToken = default)
            => UpdateListImplAsync(listID, listPost, cancellationToken);

        /// <summary>Deletes a custom list with its titles, likes, follows and comments. It can't be undone.</summary>
        /// <param name="listID">The list ID.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="listID" /> is zero.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if the list doesn't exist.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope. Recommendation lists can't be deleted.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/delete-list">Simkl API Documentation: Delete a list</see></para>
        /// </remarks>
        public Task<SimklResponse> DeleteListAsync(uint listID, CancellationToken cancellationToken = default)
            => DeleteListImplAsync(listID, cancellationToken);

        /// <summary>
        /// Adds titles to a custom list, or moves titles and changes their notes.
        /// <para>New titles are added at the end, in the posted order. Existing titles only move with <see cref="SimklCustomListItemPost.UserPosition" /> or <paramref name="allowReorder" />.</para>
        /// </summary>
        /// <param name="listID">The list ID.</param>
        /// <param name="itemsPost">The titles.</param>
        /// <param name="allowReorder">Whether existing titles are moved to their posted order.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCustomListItemsResponse" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="listID" /> is zero, or <paramref name="itemsPost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if no title, more than 1000 titles, or a title without an ID and a title are posted.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if the list doesn't exist.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope. Auto and recommendation lists can't be changed.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/add-list-items">Simkl API Documentation: Add titles to a list</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomListItemsResponse>> AddItemsAsync(uint listID, SimklCustomListItemsPost itemsPost, bool? allowReorder = null,
            CancellationToken cancellationToken = default)
            => AddItemsImplAsync(listID, itemsPost, allowReorder, cancellationToken);

        /// <summary>Removes titles from a custom list.</summary>
        /// <param name="listID">The list ID.</param>
        /// <param name="itemsPost">The titles.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCustomListItemsResponse" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="listID" /> is zero, or <paramref name="itemsPost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if no title, more than 1000 titles, or a title without an ID and a title are posted.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if the list doesn't exist.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/remove-list-items">Simkl API Documentation: Remove titles from a list</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomListItemsResponse>> RemoveItemsAsync(uint listID, SimklCustomListItemsPost itemsPost,
            CancellationToken cancellationToken = default)
            => RemoveItemsImplAsync(listID, itemsPost, cancellationToken);

        /// <summary>
        /// Adds titles to the favorites of the user. Each title goes to the favorite list of its media type, which Simkl creates with the first favorite.
        /// </summary>
        /// <param name="itemsPost">The titles.</param>
        /// <param name="allowReorder">Whether existing titles are moved to their posted order.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCustomListItemsResponse" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="itemsPost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if no title, more than 1000 titles, or a title without an ID and a title are posted.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/add-favorites">Simkl API Documentation: Add favorites</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomListItemsResponse>> AddFavoritesAsync(SimklCustomListItemsPost itemsPost, bool? allowReorder = null,
            CancellationToken cancellationToken = default)
            => AddFavoritesImplAsync(itemsPost, allowReorder, cancellationToken);

        /// <summary>Removes titles from the favorites of the user.</summary>
        /// <param name="itemsPost">The titles.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklCustomListItemsResponse" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="itemsPost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if no title, more than 1000 titles, or a title without an ID and a title are posted.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/remove-favorites">Simkl API Documentation: Remove favorites</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklCustomListItemsResponse>> RemoveFavoritesAsync(SimklCustomListItemsPost itemsPost,
            CancellationToken cancellationToken = default)
            => RemoveFavoritesImplAsync(itemsPost, cancellationToken);
    }
}
