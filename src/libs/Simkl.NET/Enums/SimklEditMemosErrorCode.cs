namespace SimklNET
{
    /// <summary>Determines why a memo could not be edited.</summary>
    [SimklEnum]
    public enum SimklEditMemosErrorCode
    {
        /// <summary>An unknown error.</summary>
        Unspecified,

        /// <summary>The memo contains too many line breaks.</summary>
        MemoNewlines,

        /// <summary>The memo contains too many consecutive line breaks.</summary>
        MemoNewlineRun
    }
}
