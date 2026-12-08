using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.ActivityFlow
{
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable no-active-Activity policy for the Activity visibility rule contract.")]
    public enum ActivityVisibilityNoActivePolicy
    {
        Hidden = 0,
        Visible = 1
    }
}
