namespace SimklNET
{
    /// <summary>
    /// Provides access to the Simkl redirect, which links to Simkl and resolves external IDs (IMDB, TMDB, TVDB, MAL, ...) to Simkl IDs.
    /// <para>
    /// Simkl answers with a redirect to the target. <see cref="ResolveAsync" /> reads it without following it, and
    /// <see cref="CreateRedirectUrl" /> creates a link, which the user opens in a browser.
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/redirect">Simkl API Documentation - Redirect &amp; deep-linking</see> section.</para>
    /// </summary>
    /// <remarks>
    /// The redirect is meant for single items, not for mapping IDs in bulk: Simkl blocks clients, which send more than a few thousand
    /// redirect requests a day, from the whole API. Cache the resolved Simkl IDs.
    /// </remarks>
    public sealed partial class SimklRedirectModule
    {
        /// <summary>
        /// Resolves an item and reads the target of its redirect, without following it.
        /// <para>
        /// With <see cref="SimklRedirectTarget.Simkl" />, the target is the page of the item or the episode on simkl.com, so
        /// <see cref="SimklRedirect.SimklID" /> is the Simkl ID of the item.
        /// </para>
        /// </summary>
        /// <param name="parameters">The item: at least one ID or the title.</param>
        /// <param name="target">The target of the redirect.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklRedirect" />. Its status code is the one
        /// of the redirect (<c>301</c>), which counts as a success.
        /// <para>
        /// If Simkl doesn't find the item, it redirects to its home page or search page: then <see cref="SimklRedirect.SimklID" /> is not set.
        /// </para>
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="parameters" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="parameters" /> has neither an ID nor a title, or its season is 0.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="target" /> is unspecified.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para>
        /// <see cref="SimklRedirectTarget.Watched" /> needs the user's Simkl session, so it only redirects to the sign-in page here:
        /// use <see cref="CreateRedirectUrl" /> for it.
        /// </para>
        /// <para><see href="https://api.simkl.org/api-reference/simkl/redirect">Simkl API Documentation: Resolve any ID and redirect to Simkl</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklRedirect>> ResolveAsync(SimklRedirectParameters parameters, SimklRedirectTarget target = SimklRedirectTarget.Simkl,
            CancellationToken cancellationToken = default)
            => ResolveImplAsync(parameters, target, cancellationToken);

        /// <summary>
        /// Creates the URL of a redirect, which the user opens in a browser, e.g. as a link to Simkl, to a trailer, to share the item
        /// or to mark it as watched. Uses the current <see cref="SimklClient.ClientID" />, app name and app version.
        /// <para>No request is sent.</para>
        /// </summary>
        /// <param name="parameters">The item: at least one ID or the title.</param>
        /// <param name="target">The target of the redirect.</param>
        /// <returns>The URL of the redirect on <c>https://api.simkl.com/redirect</c>.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="parameters" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="parameters" /> has neither an ID nor a title, or its season is 0.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="target" /> is unspecified.</exception>
        /// <remarks>
        /// <see href="https://api.simkl.org/api-reference/simkl/redirect">Simkl API Documentation: Resolve any ID and redirect to Simkl</see>
        /// </remarks>
        public string CreateRedirectUrl(SimklRedirectParameters parameters, SimklRedirectTarget target = SimklRedirectTarget.Simkl)
            => CreateRedirectUrlImpl(parameters, target);
    }
}
