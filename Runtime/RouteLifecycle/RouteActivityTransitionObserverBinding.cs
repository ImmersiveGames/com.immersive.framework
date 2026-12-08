using UnityEngine;
using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.RouteLifecycle
{
    /// <summary>
    /// Explicit discovery boundary for Route-scoped Activity transition observers.
    /// Place this component beneath a Route-owned scene composition root. Observers
    /// on this GameObject and its descendants are notified while that Route scope is active.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Immersive Framework/Framework Observe Activity Changes")]
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Explicit Route composition boundary for observing committed Activity transitions.")]
    public sealed class RouteActivityTransitionObserverBinding : MonoBehaviour
    {
    }
}
