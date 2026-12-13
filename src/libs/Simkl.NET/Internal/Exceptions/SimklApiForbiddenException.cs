namespace SimklNET
{
    public sealed partial class SimklApiForbiddenException
    {
        internal SimklApiForbiddenException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
