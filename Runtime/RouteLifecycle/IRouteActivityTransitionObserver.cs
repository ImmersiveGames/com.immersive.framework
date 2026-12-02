using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.RouteLifecycle
{
    /// <summary>Observes committed Activity transitions while its Route composition is active.</summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Route-scoped observation of committed Activity transitions under IF-ADR-041.")]
    public interface IRouteActivityTransitionObserver
    {
        void OnActivityTransitionCommitted(RouteActivityTransitionContext context);
    }
}
