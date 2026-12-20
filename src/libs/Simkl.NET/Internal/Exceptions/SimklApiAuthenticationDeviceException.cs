namespace SimklNET
{
    public sealed partial class SimklApiAuthenticationDeviceException
    {
        internal SimklApiAuthenticationDeviceException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(exceptionMessage, parameters, innerException)
        {
        }
    }
}
