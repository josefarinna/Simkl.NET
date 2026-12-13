namespace SimklNET
{
    public partial class SimklPostValidationException
    {
        internal SimklPostValidationException(string message, Exception? innerException = null) : base(message, innerException)
        {
        }

        internal SimklPostValidationException(string propertyName, string message, Exception? innerException = null)
            : this(message, innerException)
            => PropertyName = propertyName;
    }
}
