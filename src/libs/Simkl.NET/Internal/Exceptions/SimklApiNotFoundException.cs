namespace SimklNET
{
    public partial class SimklApiNotFoundException
    {
        internal SimklApiNotFoundException(string message, ExceptionParameters parameters, Exception? innerException = null)
            : base(message, parameters, innerException)
        {
        }

        internal SimklApiNotFoundException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
