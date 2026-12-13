namespace SimklNET
{
    /// <summary>
    /// Exception, that will be thrown, if the client ID is missing, wrong or suspended, or if a throttling block is still active
    /// (status code 412, error <c>client_id_failed</c>).
    /// </summary>
    public sealed partial class SimklApiClientIDFailedException : SimklApiException
    {
    }
}
