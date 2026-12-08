using Immersive.Framework.Authoring;
using UnityEngine;
using Immersive.Framework.ApiStatus;
using Immersive.Framework.ContentFlow;
using Immersive.Framework.LocalContribution;
using Immersive.Framework.Common;

namespace Immersive.Framework.RouteLifecycle
{
    /// <summary>
    /// Scene-authored boundary for Route-scoped content.
    /// Route Lifecycle uses this component to notify local receivers; it does not own GameObject visibility.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Immersive Framework/Immersive Framework Route Lifecycle Binding")]
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable scene-authored Route content ownership and callback boundary under IF-ADR-041 Amendment 002.")]
    public sealed class RouteContentContribution : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Route asset that owns this contribution. Use the Route whose composition includes this scene: its Primary Scene or an execution-ready Additional Scene in its Route Content Profile.")]
        private RouteAsset route;

        [SerializeField]
        [Tooltip("Explicit local content id for this scene-authored Route contribution. Required for F5 local identity. GameObject names and hierarchy paths are diagnostics only and are not used as fallback.")]
        private string localContentId = string.Empty;

        [SerializeField]
        [Tooltip("Records Required/Optional policy metadata. Route-local content callbacks do not reject a Route based on missing contributions or this value.")]
        private FrameworkContentRequiredness requiredness = FrameworkContentRequiredness.Required;

        public RouteAsset Route => route;

        public FrameworkContentRequiredness Requiredness => requiredness;

        public LocalContentScopeKind LocalScopeKind => LocalContentScopeKind.SceneAuthored;

        public string LocalContentIdText => !string.IsNullOrWhiteSpace(localContentId)
            ? localContentId.NormalizeText()
            : string.Empty;

        public bool HasExplicitLocalContentId => !string.IsNullOrWhiteSpace(localContentId);

        public bool TryGetLocalContentId(out LocalContentId localId)
        {
            if (!HasExplicitLocalContentId)
            {
                localId = default;
                return false;
            }

            localId = LocalContentId.From(localContentId);
            return true;
        }

        internal bool IsSceneBinding => gameObject.scene.IsValid() && gameObject.scene.isLoaded;

        internal string ObjectName => gameObject.ToDiagnosticText(x => x.name, "<missing>");

        internal string SceneName => gameObject != null && gameObject.scene.IsValid()
            ? gameObject.scene.name
            : "<no-scene>";

        internal bool MatchesRoute(RouteAsset candidateRoute)
        {
            if (candidateRoute == null || !IsSceneBinding)
            {
                return false;
            }

            return route != null && ReferenceEquals(route, candidateRoute);
        }
    }
}
