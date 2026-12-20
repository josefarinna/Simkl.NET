namespace SimklNET
{
    /// <summary>
    /// Base class of the exceptions, which are thrown, if there is an error during authentication:
    /// <see cref="SimklApiAuthenticationOAuthException" /> and <see cref="SimklApiAuthenticationDeviceException" />.
    /// </summary>
    public abstract partial class SimklApiAuthenticationException : SimklApiException
    {
    }
}