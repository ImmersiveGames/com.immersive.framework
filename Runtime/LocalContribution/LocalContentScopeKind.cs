using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.LocalContribution
{
    /// <summary>
    /// Stable vocabulary classifying the local contribution scope inside a known content owner.
    /// This is not a target id, GameObject name, scene name or hierarchy path.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable local scene-contribution scope vocabulary under IF-ADR-009 Amendment 001.")]
    public enum LocalContentScopeKind
    {
        /// <summary>
        /// Invalid default value. Local content identity must always declare an explicit local scope kind.
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// Local contribution authored directly in a scene and discovered through a known content scope.
        /// </summary>
        SceneAuthored = 10
    }
}
