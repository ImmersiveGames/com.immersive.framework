using Immersive.Framework.ApiStatus;
namespace Immersive.Framework.RouteLifecycle
{
    /// <summary>
    /// Identifies the lifecycle phase represented by a Route content callback context.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable Route content lifecycle phase vocabulary; numeric values are preserved.")]
    public enum RouteContentLifecyclePhase
    {
        None = 0,
        Entered = 1,
        Exited = 2
    }
}
