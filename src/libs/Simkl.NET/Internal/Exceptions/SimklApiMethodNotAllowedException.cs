namespace SimklNET
{
    public sealed partial class SimklApiMethodNotAllowedException
    {
        internal SimklApiMethodNotAllowedException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
