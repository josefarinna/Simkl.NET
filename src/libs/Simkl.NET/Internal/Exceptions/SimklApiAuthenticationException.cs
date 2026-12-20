namespace SimklNET
{
    public abstract partial class SimklApiAuthenticationException
    {
        internal SimklApiAuthenticationException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(exceptionMessage, parameters, innerException)
        {
        }
    }
}
