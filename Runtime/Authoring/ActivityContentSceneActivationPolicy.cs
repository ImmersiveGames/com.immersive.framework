using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.Authoring
{
    /// <summary>
    /// Controls when Activity-owned additive scene content may become active.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Experimental, "Opt-in Activity scene activation boundary; requires staged-root authoring and validation.")]
    public enum ActivityContentSceneActivationPolicy
    {
        /// <summary>Preserves the existing behavior: Unity activates the scene as it loads.</summary>
        ActivateOnLoad = 0,

        /// <summary>Loads a single inactive content root and activates it after Activity authority commits.</summary>
        ActivateAfterActivityCommit = 1
    }
}
