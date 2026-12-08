using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.Audio
{
    /// <summary>
    /// Stable vocabulary defining which explicit BGM intent an Activity publishes.
    /// Absence of an Activity binding publishes no BGM intent and therefore preserves the confirmed
    /// sticky presentation.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable optional Activity BGM intent policy under IF-ADR-013 Amendment 001.")]
    public enum FrameworkBgmActivityPolicy
    {
        /// <summary>
        /// Play the Activity cue when authored; otherwise inherit the complete current Route intent.
        /// </summary>
        UseOwnOrRoute = 0,

        /// <summary>
        /// Play the Activity cue when authored; otherwise publish no request and preserve the
        /// current confirmed presentation. Route exit does not stop that presentation.
        /// </summary>
        UseOwnOrPreserveCurrent = 1,

        /// <summary>
        /// Explicitly inherit the complete current Route intent.
        /// </summary>
        UseRoute = 2,

        /// <summary>
        /// Explicitly request silence/stop.
        /// </summary>
        Silence = 3
    }
}
