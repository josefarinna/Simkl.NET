namespace SimklNET
{
    /// <summary>Determines the type of a video of a title.</summary>
    [SimklEnum]
    public enum SimklTrailerType
    {
        /// <summary>An invalid video type.</summary>
        Unspecified,

        /// <summary>A trailer.</summary>
        Trailer,

        /// <summary>A teaser.</summary>
        Teaser,

        /// <summary>A clip.</summary>
        Clip,

        /// <summary>A featurette.</summary>
        Featurette,

        /// <summary>A behind-the-scenes video.</summary>
        BehindTheScenes,

        /// <summary>Bloopers.</summary>
        Bloopers,

        /// <summary>The opening credits.</summary>
        OpeningCredits
    }
}
