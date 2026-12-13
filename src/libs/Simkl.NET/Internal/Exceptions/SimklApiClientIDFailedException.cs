namespace SimklNET
{
    public sealed partial class SimklApiClientIDFailedException
    {
        internal SimklApiClientIDFailedException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
