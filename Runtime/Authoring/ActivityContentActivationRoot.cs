using Immersive.Framework.ApiStatus;
using UnityEngine;

namespace Immersive.Framework.Authoring
{
    /// <summary>
    /// Marks the single top-level content root of an Activity scene that opts into
    /// activation after the target Activity commits.
    /// The root must be authored inactive; all scene gameplay objects must be below it.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Immersive Framework/Activity Content Activation Root")]
    [FrameworkApiStatus(FrameworkApiStatus.Experimental, "Opt-in marker for Activity scene content held inactive until Activity authority commits.")]
    public sealed class ActivityContentActivationRoot : MonoBehaviour
    {
        internal bool IsTopLevelInactiveRoot =>
            transform.parent == null && !gameObject.activeSelf;

        internal void ActivateContent()
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }
    }
}
