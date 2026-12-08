using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.RouteLifecycle
{
    /// <summary>Observes committed Activity transitions while its Route composition is active.</summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Read-only callback for committed Activity transitions while Route composition is active.")]
    public interface IRouteActivityTransitionObserver
    {
        void OnActivityTransitionCommitted(RouteActivityTransitionContext context);
    }
}
