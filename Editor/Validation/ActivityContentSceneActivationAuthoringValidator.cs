using System;
using System.Collections.Generic;
using Immersive.Framework.Authoring;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Immersive.Framework.Editor.Validation
{
    internal static class ActivityContentSceneActivationAuthoringValidator
    {
        internal static FrameworkAuthoringValidationReport Validate(
            ActivityContentProfileAsset profile)
        {
            var report = new FrameworkAuthoringValidationReport();
            if (profile == null || !profile.HasScenes)
            {
                return report;
            }

            for (int index = 0; index < profile.Scenes.Count; index++)
            {
                ValidateEntry(
                    report,
                    profile,
                    profile.Scenes[index],
                    $"Activity Content Scene {index + 1}");
            }

            return report;
        }

        internal static void ValidateEntry(
            FrameworkAuthoringValidationReport report,
            UnityEngine.Object context,
            ActivityContentSceneEntry entry,
            string label)
        {
            if (report == null || entry == null ||
                entry.ActivationPolicy !=
                ActivityContentSceneActivationPolicy.ActivateAfterActivityCommit)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(entry.ScenePath))
            {
                return;
            }

            string issue = ValidateSceneAsset(entry.ScenePath);
            if (!string.IsNullOrWhiteSpace(issue))
            {
                report.AddError(
                    $"{label} staged activation validation failed for '{entry.ScenePath}'. {issue}",
                    context);
            }
        }

        internal static string ValidateSceneAsset(string scenePath)
        {
            if (string.IsNullOrWhiteSpace(scenePath))
            {
                return string.Empty;
            }

            var issues = new List<string>();
            Scene previewScene = default;
            try
            {
                previewScene = EditorSceneManager.OpenPreviewScene(scenePath);
                if (!previewScene.IsValid())
                {
                    issues.Add($"Scene '{scenePath}' could not be opened for staged activation validation.");
                }
                else
                {
                    GameObject[] roots = previewScene.GetRootGameObjects();
                    if (roots == null || roots.Length != 1 || roots[0] == null)
                    {
                        issues.Add("The scene must contain exactly one top-level content root.");
                    }
                    else if (!roots[0].TryGetComponent(
                                 out ActivityContentActivationRoot activationRoot))
                    {
                        issues.Add("The only top-level object must have ActivityContentActivationRoot.");
                    }
                    else if (activationRoot.transform.parent != null ||
                             activationRoot.gameObject.activeSelf)
                    {
                        issues.Add("ActivityContentActivationRoot must be a top-level object authored inactive.");
                    }
                }
            }
            catch (Exception exception)
            {
                issues.Add(
                    $"Preview validation failed. {exception.GetType().Name}: {exception.Message}");
            }
            finally
            {
                if (previewScene.IsValid() &&
                    EditorSceneManager.IsPreviewScene(previewScene))
                {
                    try
                    {
                        if (!EditorSceneManager.ClosePreviewScene(previewScene))
                        {
                            issues.Add("The preview scene could not be closed after validation.");
                        }
                    }
                    catch (Exception exception)
                    {
                        issues.Add(
                            $"Preview cleanup failed. {exception.GetType().Name}: {exception.Message}");
                    }
                }
            }

            return issues.Count == 0 ? string.Empty : string.Join(" ", issues);
        }
    }
}
