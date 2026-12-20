namespace SimklNET
{
    /// <summary>Formats secrets (tokens, codes, client secrets) for the string representation of the models, which may be logged.</summary>
    internal static class SecretFormatter
    {
        /// <summary>The text, which replaces a secret.</summary>
        internal const string Redacted = "***";

        /// <summary>Gets <see cref="Redacted" />, or <see langword="null" />, if no secret is set.</summary>
        internal static string? Redact(string? secret) => secret is null ? null : Redacted;
    }
}
