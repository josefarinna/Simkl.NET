namespace SimklNET
{
    public sealed partial class SimklApiAuthenticationOAuthException
    {
        internal SimklApiAuthenticationOAuthException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(exceptionMessage, parameters, innerException)
        {
        }
    }
}
