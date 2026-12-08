using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.Audio
{
    /// <summary>
    /// Stable vocabulary for the complete BGM intent published by a Route.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable optional Route BGM intent policy under IF-ADR-013 Amendment 001.")]
    public enum FrameworkBgmRoutePolicy
    {
        /// <summary>
        /// Play the Route cue. A cue is required.
        /// </summary>
        PlayOwn = 0,

        /// <summary>
        /// Publish no request and preserve the confirmed presentation.
        /// </summary>
        PreserveCurrent = 1,

        /// <summary>
        /// Explicitly request silence/stop.
        /// </summary>
        Silence = 2
    }
}
