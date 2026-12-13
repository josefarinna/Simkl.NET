namespace SimklNET
{
    public sealed class SimklDefaultContext(string clientID, string? clientSecret, string? userAgent) : SimklContext(clientID, clientSecret, userAgent)
    {
    }
}
