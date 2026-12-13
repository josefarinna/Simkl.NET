namespace SimklNET
{
    public sealed partial class SimklApiAuthenticationException
    {
        internal SimklApiAuthenticationException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(exceptionMessage, parameters, innerException)
        {
        }
    }
}
