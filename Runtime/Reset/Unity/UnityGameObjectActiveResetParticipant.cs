using Immersive.Framework.ApiStatus;
using Immersive.Framework.Diagnostics;
using Immersive.Logging.Records;
using UnityEngine;

namespace Immersive.Framework.Reset.Unity
{
    /// <summary>
    /// API status: Experimental. Synchronous GameObject active-state reset participant.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Immersive Framework/Reset/Unity GameObject Active Reset Participant")]
    [FrameworkApiStatus(FrameworkApiStatus.Experimental, "preview.12B Unity GameObject active reset participant using ResetSubject, not ObjectEntryDeclaration.")]
    public sealed class UnityGameObjectActiveResetParticipant : UnityResetParticipantBehaviour
    {
        [Header("GameObject Target")]
        [SerializeField] private GameObject target;
        [SerializeField] private bool captureBaselineOnEnable = true;
        [SerializeField] private bool baselineActive = true;

        #if UNITY_EDITOR
        private void Reset()
        {
            ConfigureDefaults(
                ResetParticipantRequiredness.Required,
                10,
                "GameObject Active");
            target = gameObject;
            CaptureBaseline();
        }
        #endif

        private void OnEnable()
        {
            if (captureBaselineOnEnable)
            {
                CaptureBaseline();
            }
        }

        public void CaptureBaseline()
        {
            GameObject resolvedTarget = ResolveTarget();
            if (resolvedTarget != null)
            {
                baselineActive = resolvedTarget.activeSelf;
            }
        }

        public override ResetParticipantResult Reset(ResetContext context)
        {
            GameObject resolvedTarget = ResolveTarget();
            if (resolvedTarget == null)
            {
                return ResetParticipantResult.CreateFailed(
                    CreateDescriptorForResult(context),
                    1,
                    nameof(UnityGameObjectActiveResetParticipant),
                    context.Reason,
                    "Unity GameObject active reset failed because the target GameObject is missing.");
            }

            bool captureDiagnostics = Application.isEditor || Debug.isDebugBuild;
            bool beforeActive = captureDiagnostics ? resolvedTarget.activeSelf : false;
            resolvedTarget.SetActive(baselineActive);
            if (captureDiagnostics)
            {
                bool immediateAfterActive = resolvedTarget.activeSelf;
                bool verificationSucceeded = immediateAfterActive == baselineActive;

                FrameworkLogger.Create<UnityGameObjectActiveResetParticipant>().Debug(
                    "Unity GameObject active reset immediate verification.",
                    LogFields.Field("participantId", context.Participant.ParticipantId.StableText),
                    LogFields.Field("targetName", resolvedTarget.name),
                    LogFields.Field("baselineActive", baselineActive),
                    LogFields.Field("beforeActive", beforeActive),
                    LogFields.Field("immediateAfterActive", immediateAfterActive),
                    LogFields.Field("verificationSucceeded", verificationSucceeded));
            }

            return ResetParticipantResult.CreateSucceeded(
                CreateDescriptorForResult(context),
                nameof(UnityGameObjectActiveResetParticipant),
                context.Reason,
                "Unity GameObject active reset completed.");
        }

        private GameObject ResolveTarget()
        {
            return target != null ? target : gameObject;
        }
    }
}
