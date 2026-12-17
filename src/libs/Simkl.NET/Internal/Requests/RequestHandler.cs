using System.Net;
using System.Net.Http.Headers;

namespace SimklNET
{
    internal static partial class RequestHandler
    {
        internal static async Task<SimklResponse> ExecuteNoContentRequestAsync(SimklContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            using RequestResponse response = await ExecuteRequestAsync(false, context, request, cancellationToken).ConfigureAwait(false);
            return SimklResponse.Create(response.ResponseMessage.StatusCode, response.SimklHeaders, response.ResponseMessage.Headers);
        }

        internal static async Task<SimklResponse<TResponseContentType>> ExecuteSingleItemRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, CancellationToken cancellationToken = default)
            where TResponseContentType : class
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            TResponseContentType? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return SimklResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        internal static async Task<SimklListResponse<TResponseContentType>> ExecuteListRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, CancellationToken cancellationToken = default)
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonArrayAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return SimklListResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        /// <summary>
        /// Executes a request, whose response is an array, a single item, <c>null</c> or an object with an <c>error</c> (like a random pick
        /// without a match). A single item is returned as a list with one item, <c>null</c> and errors as an empty list.
        /// </summary>
        internal static async Task<SimklListResponse<TResponseContentType>> ExecuteItemsRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, CancellationToken cancellationToken = default)
            where TResponseContentType : class
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonItemsAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return SimklListResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        /// <summary>
        /// Executes a request, whose response is a single item, or <c>null</c> or an empty array without a match (like a search by file).
        /// Without a match, the response has no content.
        /// </summary>
        internal static async Task<SimklResponse<TResponseContentType>> ExecuteOptionalItemRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, CancellationToken cancellationToken = default)
            where TResponseContentType : class
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            TResponseContentType? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                IReadOnlyList<TResponseContentType> items =
                    await response.ResponseContentStream.ReadAsJsonItemsAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);

                responseContent = items.Count > 0 ? items[0] : null;
            }

            return SimklResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        internal static async Task<SimklPagedResponse<TResponseContentType>> ExecutePagedListRequestAsync<TResponseContentType>(
            SimklContext context, RequestBase request, Func<uint?, uint?, RequestBase>? requestBuilder, CancellationToken cancellationToken = default)
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                // Simkl answers with null instead of an empty array, if nothing matches the filters (like those of the TV shows by genre).
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonArrayAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false) ?? [];
            }

            var pagedResponse = SimklPagedResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.SimklHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);

            pagedResponse.Context = context;
            pagedResponse.RequestBuilder = requestBuilder;

            return pagedResponse;
        }

        /// <summary>
        /// Executes a request, whose response is a redirect, without following it, and reads the target from the <c>Location</c> header.
        /// <para>If the HTTP client follows the redirect anyway, the target is the URI of its last request.</para>
        /// </summary>
        internal static async Task<SimklResponse<SimklRedirect>> ExecuteRedirectRequestAsync(SimklContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            using RequestResponse response = await ExecuteRequestAsync(false, context, request, cancellationToken).ConfigureAwait(false);
            HttpResponseMessage responseMessage = response.ResponseMessage;

            Uri? location = GetRedirectLocation(context, responseMessage);
            SimklRedirect? redirect = location != null ? RedirectLocationParser.Parse(location) : null;

            var redirectResponse = SimklResponse<SimklRedirect>.Create(responseMessage.StatusCode, redirect, response.SimklHeaders,
                responseMessage.Headers, responseMessage.Content?.Headers);

            redirectResponse.IsRedirectExpected = true;
            return redirectResponse;
        }

        /// <summary>
        /// Builds the absolute URL of a request, with the required query parameters, without sending it.
        /// It is used for links, which the user opens in a browser.
        /// </summary>
        internal static string BuildRequestUrl(SimklContext context, RequestBase request)
        {
            request.Validate();
            request.BuildUri();
            AddRequiredQueryParameters(context, request);

            Uri requestUri = request.RequestUri!;
            Uri baseUri = request.IsDataRequest ? context.BaseDataUri : context.BaseUri;
            return (requestUri.IsAbsoluteUri ? requestUri : new Uri(baseUri, requestUri)).AbsoluteUri;
        }

        private static async Task<RequestResponse> ExecuteRequestAsync(bool withContent, SimklContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            PrepareRequest(context, request);

            HttpClient httpClient = context.GetHttpClient(request.FollowsRedirects);

            HttpResponseMessage responseMessage = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false);

            try
            {
                SimklResponseHeaders simklHeaders = ParseSimklResponseHeaders(responseMessage.Headers);

                if (!responseMessage.IsSuccessStatusCode && (request.FollowsRedirects || !IsRedirectStatusCode(responseMessage.StatusCode)))
                {
                    await HandleErrorAsync(request, responseMessage, simklHeaders, false, cancellationToken).ConfigureAwait(false);
                }

                if (withContent)
                {
                    Stream responseContentStream = Stream.Null;

                    if (responseMessage.StatusCode != HttpStatusCode.NoContent && responseMessage.Content != null)
                    {
#if NET5_0_OR_GREATER
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage, cancellationToken).ConfigureAwait(false);
#else
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage).ConfigureAwait(false);
#endif
                    }

                    return new ContentRequestResponse
                    {
                        ResponseMessage = responseMessage,
                        ResponseContentStream = responseContentStream,
                        SimklHeaders = simklHeaders
                    };
                }

                return new RequestResponse
                {
                    ResponseMessage = responseMessage,
                    SimklHeaders = simklHeaders
                };
            }
            catch
            {
                responseMessage.Dispose();
                throw;
            }
        }

        private static void PrepareRequest(SimklContext context, RequestBase request)
        {
            request.Validate();
            request.BuildUri();
            AddRequiredQueryParameters(context, request);
            AddRequestMessageHeaders(context, request);
        }

        /// <summary>
        /// Appends the URL parameters, which Simkl requires on every request: <c>client_id</c>, <c>app-name</c> and <c>app-version</c>.
        /// </summary>
        private static void AddRequiredQueryParameters(SimklContext context, RequestBase request)
        {
            string requestUri = request.RequestUri?.OriginalString ?? string.Empty;
            char separator = requestUri.Contains('?') ? '&' : '?';

            string requiredQueryParameters = $"{Constants.Request.QueryParameters.ClientID}={Uri.EscapeDataString(context.ClientID)}"
                + $"&{Constants.Request.QueryParameters.AppName}={Uri.EscapeDataString(context.AppName)}"
                + $"&{Constants.Request.QueryParameters.AppVersion}={Uri.EscapeDataString(context.AppVersion)}";

            var relativeUri = new Uri($"{requestUri}{separator}{requiredQueryParameters}", UriKind.Relative);

            // Data files are on another host, so they get an absolute URI, which the HttpClient uses instead of its base address.
            request.RequestUri = request.IsDataRequest ? new Uri(context.BaseDataUri, relativeUri) : relativeUri;
        }

        private static void AddRequestMessageHeaders(SimklContext context, RequestBase request)
        {
            const string AuthenticationScheme = "Bearer";

            if (!string.IsNullOrWhiteSpace(context.UserAgent))
            {
                request.Headers.UserAgent.ParseAdd(context.UserAgent);
            }

            SimklOAuthRequirement oauthRequirement = request.OAuthRequirement;

            if (oauthRequirement == SimklOAuthRequirement.NotRequired)
            {
                return;
            }

            if (context.IgnoreOAuthIfOptional && (oauthRequirement == SimklOAuthRequirement.Optional
                || oauthRequirement == SimklOAuthRequirement.OptionalButMightBeRequired))
            {
                return;
            }

            if (context.Authorization is SimklAuthorization authorization && authorization.IsValid)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue(AuthenticationScheme, authorization.AccessToken);
            }
        }

        internal static bool IsRedirectStatusCode(HttpStatusCode statusCode)
            => (int)statusCode is >= 300 and <= 399 && statusCode != HttpStatusCode.NotModified;

        private static Uri? GetRedirectLocation(SimklContext context, HttpResponseMessage responseMessage)
        {
            Uri? requestUri = responseMessage.RequestMessage?.RequestUri;

            if (IsRedirectStatusCode(responseMessage.StatusCode))
            {
                Uri? location = responseMessage.Headers.Location ?? GetUnparsedLocation(responseMessage);

                return location is { IsAbsoluteUri: false } && requestUri is { IsAbsoluteUri: true }
                    ? new Uri(requestUri, location)
                    : location;
            }

            // A client, which follows redirects, ends with the request of the target, which is not on the API host.
            return requestUri is { IsAbsoluteUri: true } && !string.Equals(requestUri.Host, context.BaseUri.Host, StringComparison.OrdinalIgnoreCase)
                ? requestUri
                : null;
        }

        /// <summary>Reads a location, which the headers could not parse, like one with unescaped spaces in its query.</summary>
        private static Uri? GetUnparsedLocation(HttpResponseMessage responseMessage)
        {
            const string LocationHeaderName = "Location";

            return responseMessage.Headers.TryGetValues(LocationHeaderName, out IEnumerable<string>? values)
                && values.FirstOrDefault() is string value
                && Uri.TryCreate(value.Trim(), UriKind.RelativeOrAbsolute, out Uri? location)
                ? location
                : null;
        }

#if NET5_0_OR_GREATER
        private static Task<Stream> GetResponseContentStreamAsync(HttpResponseMessage responseMessage, CancellationToken cancellationToken = default)
            => responseMessage.Content.ReadAsStreamAsync(cancellationToken);
#else
        private static Task<Stream> GetResponseContentStreamAsync(HttpResponseMessage responseMessage)
            => responseMessage.Content.ReadAsStreamAsync();
#endif
    }

    internal record class RequestResponse : IDisposable
    {
        internal required HttpResponseMessage ResponseMessage { get; init; }

        internal required SimklResponseHeaders SimklHeaders { get; init; }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
                ResponseMessage.Dispose();
        }
    }

    internal record class ContentRequestResponse : RequestResponse
    {
        internal required Stream ResponseContentStream { get; init; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                ResponseContentStream.Dispose();

            base.Dispose(disposing);
        }
    }
}
