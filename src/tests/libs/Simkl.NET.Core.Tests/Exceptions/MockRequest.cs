#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET
{
    internal sealed class MockRequest(HttpMethod method, Uri? requestUri, string objectID, SimklRequestObjectType requestObjectType = SimklRequestObjectType.None)
        : RequestBase(method, requestUri)
    {
        internal override SimklOAuthRequirement OAuthRequirement => throw new NotImplementedException();

        internal override SimklRequestObjectType RequestObjectType => requestObjectType;

        internal override string ObjectID => objectID;

        internal override void BuildUri() => throw new NotImplementedException();
    }
}
