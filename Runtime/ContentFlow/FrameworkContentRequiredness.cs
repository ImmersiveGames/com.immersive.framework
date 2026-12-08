using Immersive.Framework.ApiStatus;
namespace Immersive.Framework.ContentFlow
{
    /// <summary>
    /// Stable Required/Optional value vocabulary. Each owning contract defines whether and how the value affects its lifecycle.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable Required/Optional vocabulary; behavior is defined by each owning contract.")]
    public enum FrameworkContentRequiredness
    {
        Optional = 0,
        Required = 10
    }
}
