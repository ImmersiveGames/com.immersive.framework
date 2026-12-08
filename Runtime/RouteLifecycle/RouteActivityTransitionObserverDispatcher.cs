using System;
using System.Collections.Generic;
using Immersive.Framework.Authoring;
using Immersive.Framework.Diagnostics;
using Immersive.Framework.SceneLifecycle;
using UnityEngine;

namespace Immersive.Framework.RouteLifecycle
{
    internal sealed class RouteActivityTransitionObserverDispatcher
    {
        private readonly FrameworkLogger _logger = FrameworkLogger.Create<RouteActivityTransitionObserverDispatcher>();

        internal void Dispatch(
            RouteContentDiscoveryScope scope,
            ActivityAsset previousActivity,
            ActivityAsset currentActivity,
            string source,
            string reason)
        {
            RouteAsset route = scope.Route;
            if (route == null)
            {
                return;
            }

            var context = new RouteActivityTransitionContext(
                previousActivity,
                currentActivity,
                source,
                reason);
            var notifiedObservers = new HashSet<MonoBehaviour>();

            IReadOnlyList<RouteActivityTransitionObserverBinding> observerBindings =
                SceneCompositionComponentQuery.GetComponents<RouteActivityTransitionObserverBinding>(scope);
            for (int i = 0; i < observerBindings.Count; i++)
            {
                DispatchFromRoot(observerBindings[i], route, context, notifiedObservers);
            }

            IReadOnlyList<RouteContentContribution> experimentalContributions =
                SceneCompositionComponentQuery.GetComponents<RouteContentContribution>(scope);
            for (int i = 0; i < experimentalContributions.Count; i++)
            {
                RouteContentContribution contribution = experimentalContributions[i];
                if (contribution == null || !contribution.MatchesRoute(route))
                {
                    continue;
                }

                DispatchFromRoot(contribution, route, context, notifiedObservers);
            }
        }

        private void DispatchFromRoot(
            MonoBehaviour root,
            RouteAsset route,
            RouteActivityTransitionContext context,
            HashSet<MonoBehaviour> notifiedObservers)
        {
            if (root == null || notifiedObservers == null)
            {
                return;
            }

            MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour is not IRouteActivityTransitionObserver observer ||
                    !notifiedObservers.Add(behaviour))
                {
                    continue;
                }

                try
                {
                    observer.OnActivityTransitionCommitted(context);
                }
                catch (Exception exception)
                {
                    string observerType = observer.GetType().FullName;
                    _logger.Error(
                        $"Route Activity transition observer failed. route='{route.RouteName}' observer='{observerType}' exception='{exception.GetType().Name}' message='{exception.Message}'.");
                }
            }
        }
    }
}
