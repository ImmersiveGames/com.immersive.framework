using Immersive.Framework.ApiStatus;
namespace Immersive.Framework.RouteLifecycle
{
    /// <summary>
    /// Implement this on a component under a Route Content Contribution root when scene-authored content
    /// needs to react to Route enter/exit without owning Route Lifecycle.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable read-only Enter/Exit callback contract for Route-owned local content.")]
    public interface IRouteContentLifecycleReceiver
    {
        void OnRouteContentEntered(RouteContentLifecycleContext context);

        void OnRouteContentExited(RouteContentLifecycleContext context);
    }
}
