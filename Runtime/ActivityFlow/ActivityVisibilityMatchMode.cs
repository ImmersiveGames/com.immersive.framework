using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.ActivityFlow
{
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable match mode for the Activity visibility rule contract.")]
    public enum ActivityVisibilityMatchMode
    {
        VisibleWhenAnyListedActivityIsActive = 0,
        HiddenWhenAnyListedActivityIsActive = 1
    }
}
