namespace SimklNET
{
    public sealed partial class SimklApiConflictException
    {
        internal SimklApiConflictException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
