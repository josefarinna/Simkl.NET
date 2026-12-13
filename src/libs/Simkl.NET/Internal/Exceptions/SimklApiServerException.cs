namespace SimklNET
{
    public sealed partial class SimklApiServerException
    {
        internal SimklApiServerException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
