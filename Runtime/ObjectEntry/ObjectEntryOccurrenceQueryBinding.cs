using Immersive.Framework.ApiStatus;
using Immersive.Framework.Identity;
using Immersive.Framework.RuntimeContent;
using UnityEngine;

namespace Immersive.Framework.ObjectEntry
{
    /// <summary>
    /// Owner-bound access point for read-only Object Entry occurrence queries and physical recognition.
    /// Framework Runtime Content binds it when the containing Route or Activity commits and unbinds it on
    /// rollback, release or host teardown. The owner defines access lifetime only; each query input selects
    /// or identifies the candidate occurrence without transferring owner authority.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Immersive Framework/Object Entry/Framework Find Tracked Object")]
    [FrameworkApiStatus(FrameworkApiStatus.Experimental, "Owner-bound Object Entry occurrence and physical recognition query anchor.")]
    public sealed class ObjectEntryOccurrenceQueryBinding : MonoBehaviour, IObjectEntryOccurrenceQuery, IObjectEntryRecognitionQuery
    {
        private const string UnboundDiagnostic =
            "Object Entry occurrence query is not bound to a committed Route or Activity owner.";
        private const string RecognitionUnboundDiagnostic =
            "Object Entry recognition query is not bound to a committed Route or Activity owner.";

        private StableObjectBindingRegistry _registry;
        private RuntimeContentOwner _owner;

        /// <inheritdoc />
        public ObjectEntryOccurrenceResolution Resolve(StableObjectReference reference)
        {
            if (!reference.TryGetObjectEntryId(out ObjectEntryId objectEntryId)
                || !reference.TryGetOwnerSelector(
                    out FrameworkIdentityKey? ownerSelector,
                    out RuntimeDefinitionToken? ownerDefinitionSelector))
            {
                return new ObjectEntryOccurrenceResolution(
                    ObjectEntryOccurrenceResolutionStatus.InvalidReference,
                    null,
                    "Object Entry occurrence query requires a valid ObjectEntryId and typed optional owner selector.");
            }

            StableObjectBindingRegistry registry = _registry;
            if (registry == null)
            {
                return new ObjectEntryOccurrenceResolution(
                    ObjectEntryOccurrenceResolutionStatus.Unavailable,
                    null,
                    UnboundDiagnostic);
            }

            if (!registry.TryResolve(
                    objectEntryId,
                    ownerSelector,
                    ownerDefinitionSelector,
                    out StableObjectBinding binding,
                    out StableObjectBindingResolutionStatus status,
                    out string diagnostic))
            {
                ObjectEntryOccurrenceResolutionStatus publicStatus = status switch
                {
                    StableObjectBindingResolutionStatus.Ambiguous => ObjectEntryOccurrenceResolutionStatus.Ambiguous,
                    StableObjectBindingResolutionStatus.InvalidRequest => ObjectEntryOccurrenceResolutionStatus.InvalidReference,
                    _ => ObjectEntryOccurrenceResolutionStatus.Unavailable
                };
                return new ObjectEntryOccurrenceResolution(publicStatus, null, diagnostic);
            }

            GameObject occurrence = binding?.PhysicalObject;
            return occurrence == null
                ? new ObjectEntryOccurrenceResolution(
                    ObjectEntryOccurrenceResolutionStatus.Unavailable,
                    null,
                    $"Object Entry '{objectEntryId.StableText}' is no longer physically available.")
                : new ObjectEntryOccurrenceResolution(
                    ObjectEntryOccurrenceResolutionStatus.Resolved,
                    occurrence,
                    diagnostic);
        }

        /// <inheritdoc />
        public ObjectEntryRecognitionResult Recognize(Collider candidate)
        {
            if (ReferenceEquals(candidate, null))
            {
                return new ObjectEntryRecognitionResult(
                    ObjectEntryRecognitionStatus.Invalid,
                    "Object Entry recognition requires a live Collider candidate.");
            }

            if (candidate == null)
            {
                return new ObjectEntryRecognitionResult(
                    ObjectEntryRecognitionStatus.Unavailable,
                    "The supplied Collider candidate has been destroyed and is no longer physically available.");
            }

            ObjectEntryDeclaration declaration = candidate.GetComponentInParent<ObjectEntryDeclaration>(true);
            if (declaration == null)
            {
                return new ObjectEntryRecognitionResult(
                    ObjectEntryRecognitionStatus.Unrecognized,
                    "No Object Entry declaration exists in the Collider candidate's ancestor chain.");
            }

            if (!declaration.TryGetObjectEntryId(out ObjectEntryId objectEntryId))
            {
                return new ObjectEntryRecognitionResult(
                    ObjectEntryRecognitionStatus.Invalid,
                    "The nearest Object Entry declaration has an invalid ObjectEntryId.");
            }

            GameObject declarationRoot = declaration.gameObject;
            if (declarationRoot == null)
            {
                return new ObjectEntryRecognitionResult(
                    ObjectEntryRecognitionStatus.Unavailable,
                    "The nearest Object Entry declaration is no longer physically available.");
            }

            StableObjectBindingRegistry registry = _registry;
            if (registry == null)
            {
                return new ObjectEntryRecognitionResult(
                    ObjectEntryRecognitionStatus.Unavailable,
                    RecognitionUnboundDiagnostic);
            }

            if (!registry.TryRecognizeOccurrence(
                    objectEntryId,
                    declarationRoot,
                    out StableObjectBinding binding,
                    out StableObjectBindingResolutionStatus status,
                    out string diagnostic))
            {
                ObjectEntryRecognitionStatus publicStatus = status == StableObjectBindingResolutionStatus.Ambiguous
                    ? ObjectEntryRecognitionStatus.Ambiguous
                    : ObjectEntryRecognitionStatus.Unavailable;
                return new ObjectEntryRecognitionResult(publicStatus, diagnostic);
            }

            return new ObjectEntryRecognitionResult(
                objectEntryId,
                binding.PhysicalObject,
                diagnostic);
        }

        internal bool CanBindRuntime(
            StableObjectBindingRegistry registry,
            RuntimeContentOwner owner,
            out string diagnostic)
        {
            diagnostic = string.Empty;
            if (registry == null || !owner.IsValid
                || (owner.Scope != RuntimeContentScope.Route && owner.Scope != RuntimeContentScope.Activity))
            {
                diagnostic = "Object Entry query binding requires a Runtime Content registry and an exact Route or Activity owner.";
                return false;
            }

            if (_registry != null)
            {
                if (_registry == registry && _owner == owner)
                {
                    diagnostic = "Object Entry query binding is already bound to this owner.";
                    return true;
                }

                diagnostic = $"Object Entry query binding is already bound to owner '{_owner.StableText}'.";
                return false;
            }

            return true;
        }

        internal bool TryBindRuntime(
            StableObjectBindingRegistry registry,
            RuntimeContentOwner owner,
            out string diagnostic)
        {
            if (!CanBindRuntime(registry, owner, out diagnostic)) return false;
            _registry = registry;
            _owner = owner;
            return true;
        }

        internal void UnbindRuntime(StableObjectBindingRegistry registry, RuntimeContentOwner owner)
        {
            if (_registry != registry || _owner != owner) return;
            _registry = null;
            _owner = default;
        }
    }
}
