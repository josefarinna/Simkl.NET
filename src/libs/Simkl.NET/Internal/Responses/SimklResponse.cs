using System.Net;
using System.Net.Http.Headers;

namespace SimklNET
{
    public partial class SimklResponse
    {
        internal static SimklResponse Create(HttpStatusCode statusCode, SimklResponseHeaders? simklHeaders, HttpResponseHeaders? headers)
            => new()
            {
                SimklHeaders = simklHeaders,
                Headers = headers,
                StatusCode = statusCode
            };
    }

    public partial class SimklResponse<TResponseContentType>
    {
        internal static SimklResponse<TResponseContentType> Create(HttpStatusCode statusCode, TResponseContentType? content,
            SimklResponseHeaders? simklHeaders, HttpResponseHeaders? headers, HttpContentHeaders? contentHeaders)
            => new()
            {
                SimklHeaders = simklHeaders,
                Headers = headers,
                StatusCode = statusCode,
                Content = content,
                ContentHeaders = contentHeaders
            };
    }

    public partial class SimklListResponse<TResponseContentType>
    {
        internal static new SimklListResponse<TResponseContentType> Create(HttpStatusCode statusCode, IReadOnlyList<TResponseContentType>? content,
            SimklResponseHeaders? simklHeaders, HttpResponseHeaders? headers, HttpContentHeaders? contentHeaders)
            => new()
            {
                SimklHeaders = simklHeaders,
                Headers = headers,
                StatusCode = statusCode,
                Content = content,
                ContentHeaders = contentHeaders
            };
    }

    public partial class SimklPagedResponse<TResponseContentType>
    {
        internal SimklContext? Context { get; set; }

        internal Func<uint?, uint?, RequestBase>? RequestBuilder { get; set; }

        internal static new SimklPagedResponse<TResponseContentType> Create(HttpStatusCode statusCode, IReadOnlyList<TResponseContentType>? content,
            SimklResponseHeaders? simklHeaders, HttpResponseHeaders? headers, HttpContentHeaders? contentHeaders)
            => new()
            {
                SimklHeaders = simklHeaders,
                Headers = headers,
                StatusCode = statusCode,
                Content = content,
                ContentHeaders = contentHeaders
            };
    }
}
