namespace SimklNET
{
    public partial class SimklException
    {
        internal SimklException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
