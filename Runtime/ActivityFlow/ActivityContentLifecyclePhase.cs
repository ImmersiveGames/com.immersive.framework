using Immersive.Framework.ApiStatus;
namespace Immersive.Framework.ActivityFlow
{
    /// <summary>
    /// Identifies the lifecycle phase represented by an Activity content callback context.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable Activity content lifecycle phase vocabulary; numeric values are preserved.")]
    public enum ActivityContentLifecyclePhase
    {
        None = 0,
        Entered = 1,
        Exited = 2
    }
}
