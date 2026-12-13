namespace SimklNET
{
    public sealed partial class SimklApiAuthorizationException
    {
        internal SimklApiAuthorizationException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
