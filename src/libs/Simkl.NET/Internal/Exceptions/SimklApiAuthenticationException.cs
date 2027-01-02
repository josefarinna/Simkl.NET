namespace SimklNET
{
    public abstract partial class SimklApiAuthenticationException
    {
        private protected SimklApiAuthenticationException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(exceptionMessage, parameters, innerException)
        {
        }
    }
}
