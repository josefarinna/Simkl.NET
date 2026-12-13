namespace SimklNET
{
    public sealed partial class SimklApiGatewayTimeoutException
    {
        internal SimklApiGatewayTimeoutException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
        }
    }
}
