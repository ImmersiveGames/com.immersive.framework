using Immersive.Audio.Authoring;
using Immersive.Framework.ApiStatus;

namespace Immersive.Framework.Audio
{
    /// <summary>
    /// Stable Framework-owned logical result for an optional BGM provider operation.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable optional Audio BGM operation result; physical transition timing is provider-owned.")]
    public readonly struct FrameworkBgmOperationResult
    {
        private FrameworkBgmOperationResult(
            FrameworkBgmOperation operation,
            FrameworkBgmOperationOutcome outcome,
            AudioBgmCueAsset previousConfirmedCue,
            AudioBgmCueAsset requestedCue,
            AudioBgmCueAsset confirmedCue,
            bool requestedExplicitSilence,
            bool confirmedExplicitSilence,
            string reason)
        {
            Operation = operation;
            Outcome = outcome;
            PreviousConfirmedCue = previousConfirmedCue;
            RequestedCue = requestedCue;
            ConfirmedCue = confirmedCue;
            RequestedExplicitSilence = requestedExplicitSilence;
            ConfirmedExplicitSilence = confirmedExplicitSilence;
            Reason = reason;
        }

        public FrameworkBgmOperation Operation { get; }

        public FrameworkBgmOperationOutcome Outcome { get; }

        public AudioBgmCueAsset PreviousConfirmedCue { get; }

        public AudioBgmCueAsset RequestedCue { get; }

        public AudioBgmCueAsset ConfirmedCue { get; }

        public bool RequestedExplicitSilence { get; }

        public bool ConfirmedExplicitSilence { get; }

        public string Reason { get; }

        public bool IsProviderConfirmed => Outcome == FrameworkBgmOperationOutcome.Applied
            || Outcome == FrameworkBgmOperationOutcome.Released;

        internal static FrameworkBgmOperationResult Create(
            FrameworkBgmOperation operation,
            FrameworkBgmOperationOutcome outcome,
            AudioBgmCueAsset previousConfirmedCue,
            AudioBgmCueAsset requestedCue,
            AudioBgmCueAsset confirmedCue,
            bool requestedExplicitSilence,
            bool confirmedExplicitSilence,
            string reason)
        {
            return new FrameworkBgmOperationResult(
                operation,
                outcome,
                previousConfirmedCue,
                requestedCue,
                confirmedCue,
                requestedExplicitSilence,
                confirmedExplicitSilence,
                reason);
        }
    }

    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable optional Audio BGM operation vocabulary under IF-ADR-013 Amendment 001.")]
    public enum FrameworkBgmOperation
    {
        Apply = 0,
        Release = 1,

        /// <summary>
        /// No explicit provider mutation was requested; keep the confirmed presentation unchanged.
        /// </summary>
        Preserve = 2
    }

    [FrameworkApiStatus(FrameworkApiStatus.Stable, "Stable optional Audio BGM outcome vocabulary under IF-ADR-013 Amendment 001.")]
    public enum FrameworkBgmOperationOutcome
    {
        Applied = 0,
        Released = 1,
        NoChange = 2,
        OptionalAuthorityUnavailable = 3,
        Rejected = 4
    }
}
