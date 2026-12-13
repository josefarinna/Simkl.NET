namespace SimklNET
{
    /// <summary>Exception, that will be thrown, if the path exists, but not with the used HTTP method (status code 405).</summary>
    public sealed partial class SimklApiMethodNotAllowedException : SimklApiException
    {
    }
}
