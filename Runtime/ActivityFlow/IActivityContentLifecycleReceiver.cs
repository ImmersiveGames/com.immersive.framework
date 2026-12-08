using Immersive.Framework.ApiStatus;
namespace Immersive.Framework.ActivityFlow
{
    /// <summary>
    /// Implement this on a component under an ActivityContentContribution root when scene-authored content
    /// needs to react to Activity enter/exit without owning Activity Flow.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable read-only Enter/Exit callback contract for Activity-owned local content.")]
    public interface IActivityContentLifecycleReceiver
    {
        void OnActivityContentEntered(ActivityContentLifecycleContext context);

        void OnActivityContentExited(ActivityContentLifecycleContext context);
    }
}
