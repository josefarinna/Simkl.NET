namespace SimklNET
{
    public sealed partial class SimklRequestValidationException
    {
        internal SimklRequestValidationException(string propertyName, string message, Exception? innerException = null)
            : base(propertyName, message, innerException)
        {
        }
    }
}
