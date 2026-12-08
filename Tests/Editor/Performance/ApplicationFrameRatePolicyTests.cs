using System;
using System.Reflection;
using Immersive.Framework.ApplicationLifecycle;
using Immersive.Framework.Performance;
using NUnit.Framework;
using UnityEngine;

namespace Immersive.Framework.Performance.Tests
{
    public sealed class ApplicationFrameRatePolicyTests
    {
        private int _originalTargetFrameRate;
        private int _originalVSyncCount;

        [SetUp]
        public void SetUp()
        {
            _originalTargetFrameRate = Application.targetFrameRate;
            _originalVSyncCount = QualitySettings.vSyncCount;
        }

        [TearDown]
        public void TearDown()
        {
            Application.targetFrameRate = _originalTargetFrameRate;
            QualitySettings.vSyncCount = _originalVSyncCount;
        }

        [Test]
        public void NewPolicy_DefaultsToUnityDefaults_AndValidates()
        {
            var policy = new ApplicationFrameRatePolicy();

            Assert.That(policy.Mode, Is.EqualTo(ApplicationFrameRateMode.UseUnityDefaults));
            Assert.That(policy.TargetFrameRate, Is.EqualTo(60));
            Assert.That(policy.VSyncCount, Is.EqualTo(1));
            Assert.That(policy.TryValidate(out string issue), Is.True, issue);
            Assert.That(issue, Is.Empty);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void TryValidate_TargetFrameRate_RejectsNonPositiveValues(int targetFrameRate)
        {
            ApplicationFrameRatePolicy policy = CreatePolicy(
                ApplicationFrameRateMode.TargetFrameRate,
                targetFrameRate,
                1);

            Assert.That(policy.TryValidate(out string issue), Is.False);
            Assert.That(issue, Is.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(5)]
        public void TryValidate_VerticalSync_RejectsValuesOutsideOneThroughFour(int vSyncCount)
        {
            ApplicationFrameRatePolicy policy = CreatePolicy(
                ApplicationFrameRateMode.VerticalSync,
                60,
                vSyncCount);

            Assert.That(policy.TryValidate(out string issue), Is.False);
            Assert.That(issue, Is.Not.Empty);
        }

        [Test]
        public void TryValidate_RejectsUnknownMode()
        {
            ApplicationFrameRatePolicy policy = CreatePolicy(
                (ApplicationFrameRateMode)999,
                60,
                1);

            Assert.That(policy.TryValidate(out string issue), Is.False);
            Assert.That(issue, Is.Not.Empty);
        }

        [Test]
        public void Apply_UseUnityDefaults_PreservesBothUnityValues()
        {
            SetUnityValues(72, 2);

            ApplicationFrameRateApplicationResult result =
                ApplicationFrameRatePolicyApplier.Apply(
                    new ApplicationFrameRatePolicy());

            Assert.That(result.Status, Is.EqualTo(ApplicationFrameRateApplicationStatus.SkippedUnityDefaults));
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Changed, Is.False);
            Assert.That(result.PreviousTargetFrameRate, Is.EqualTo(72));
            Assert.That(result.PreviousVSyncCount, Is.EqualTo(2));
            Assert.That(result.AppliedTargetFrameRate, Is.EqualTo(72));
            Assert.That(result.AppliedVSyncCount, Is.EqualTo(2));
            Assert.That(Application.targetFrameRate, Is.EqualTo(72));
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(2));
        }

        [Test]
        public void Apply_TargetFrameRate_DisablesVSyncAndReportsAppliedValues()
        {
            SetUnityValues(77, 2);
            ApplicationFrameRatePolicy policy = CreatePolicy(
                ApplicationFrameRateMode.TargetFrameRate,
                120,
                3);

            ApplicationFrameRateApplicationResult result =
                ApplicationFrameRatePolicyApplier.Apply(policy);

            Assert.That(result.Status, Is.EqualTo(ApplicationFrameRateApplicationStatus.Applied));
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Changed, Is.True);
            Assert.That(result.IsPlatformLimited, Is.False);
            Assert.That(result.RequestedTargetFrameRate, Is.EqualTo(120));
            Assert.That(result.RequestedVSyncCount, Is.EqualTo(3));
            Assert.That(result.PreviousTargetFrameRate, Is.EqualTo(77));
            Assert.That(result.PreviousVSyncCount, Is.EqualTo(2));
            Assert.That(result.AppliedTargetFrameRate, Is.EqualTo(120));
            Assert.That(result.AppliedVSyncCount, Is.EqualTo(0));
            Assert.That(Application.targetFrameRate, Is.EqualTo(120));
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(0));
        }

        [Test]
        public void Apply_VerticalSync_ResetsTargetRateAndReportsPlatformLimit()
        {
            SetUnityValues(60, 0);
            ApplicationFrameRatePolicy policy = CreatePolicy(
                ApplicationFrameRateMode.VerticalSync,
                90,
                3);

            ApplicationFrameRateApplicationResult result =
                ApplicationFrameRatePolicyApplier.Apply(policy);

            bool mobilePlatform =
                result.Platform == RuntimePlatform.Android ||
                result.Platform == RuntimePlatform.IPhonePlayer ||
                result.Platform == RuntimePlatform.tvOS;

            Assert.That(
                result.Status,
                Is.EqualTo(
                    mobilePlatform
                        ? ApplicationFrameRateApplicationStatus.AppliedPlatformLimited
                        : ApplicationFrameRateApplicationStatus.Applied));
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Changed, Is.True);
            Assert.That(result.IsPlatformLimited, Is.EqualTo(mobilePlatform));
            Assert.That(result.RequestedTargetFrameRate, Is.EqualTo(90));
            Assert.That(result.RequestedVSyncCount, Is.EqualTo(3));
            Assert.That(result.PreviousTargetFrameRate, Is.EqualTo(60));
            Assert.That(result.PreviousVSyncCount, Is.EqualTo(0));
            Assert.That(result.AppliedTargetFrameRate, Is.EqualTo(-1));
            Assert.That(result.AppliedVSyncCount, Is.EqualTo(3));
            Assert.That(Application.targetFrameRate, Is.EqualTo(-1));
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(3));
        }

        [TestCase(ApplicationFrameRateMode.TargetFrameRate, 0, 1)]
        [TestCase((ApplicationFrameRateMode)999, 60, 1)]
        [TestCase(ApplicationFrameRateMode.VerticalSync, 60, 5)]
        public void Apply_InvalidPolicy_IsRejectedWithoutPartialMutation(
            ApplicationFrameRateMode mode,
            int targetFrameRate,
            int vSyncCount)
        {
            SetUnityValues(83, 2);
            ApplicationFrameRatePolicy policy = CreatePolicy(
                mode,
                targetFrameRate,
                vSyncCount);

            ApplicationFrameRateApplicationResult result =
                ApplicationFrameRatePolicyApplier.Apply(policy);

            Assert.That(result.Status, Is.EqualTo(ApplicationFrameRateApplicationStatus.RejectedInvalidPolicy));
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Changed, Is.False);
            Assert.That(result.PreviousTargetFrameRate, Is.EqualTo(83));
            Assert.That(result.PreviousVSyncCount, Is.EqualTo(2));
            Assert.That(result.AppliedTargetFrameRate, Is.EqualTo(83));
            Assert.That(result.AppliedVSyncCount, Is.EqualTo(2));
            Assert.That(Application.targetFrameRate, Is.EqualTo(83));
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(2));
        }

        [Test]
        public void Apply_WhenRequestedValuesAlreadyMatch_ReportsNoChange()
        {
            SetUnityValues(90, 0);
            ApplicationFrameRatePolicy policy = CreatePolicy(
                ApplicationFrameRateMode.TargetFrameRate,
                90,
                4);

            ApplicationFrameRateApplicationResult result =
                ApplicationFrameRatePolicyApplier.Apply(policy);

            Assert.That(result.Status, Is.EqualTo(ApplicationFrameRateApplicationStatus.AppliedNoChange));
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Changed, Is.False);
            Assert.That(result.AppliedTargetFrameRate, Is.EqualTo(90));
            Assert.That(result.AppliedVSyncCount, Is.EqualTo(0));
            Assert.That(Application.targetFrameRate, Is.EqualTo(90));
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(0));
        }

        [Test]
        public void Apply_InvalidPolicyAtHostCreation_RejectsBeforeCreatingHost()
        {
            ApplicationFrameRatePolicy policy = CreatePolicy(
                ApplicationFrameRateMode.TargetFrameRate,
                0,
                1);

            ArgumentException exception = Assert.Throws<ArgumentException>(() =>
                FrameworkRuntimeHost.TryCreateWithProjectFrameRate(
                    null,
                    policy,
                    null,
                    out _,
                    out _,
                    out _));

            Assert.That(exception.ParamName, Is.EqualTo("projectFrameRatePolicy"));
        }

        [Test]
        public void Result_PlatformLimitedStatusesProjectSuccessChangeAndLimitation()
        {
            var applied = new ApplicationFrameRateApplicationResult(
                ApplicationFrameRateApplicationStatus.AppliedPlatformLimited,
                ApplicationFrameRateMode.VerticalSync,
                90,
                3,
                60,
                0,
                -1,
                3,
                RuntimePlatform.Android,
                "VSync is platform limited.");

            var noChange = new ApplicationFrameRateApplicationResult(
                ApplicationFrameRateApplicationStatus.AppliedNoChangePlatformLimited,
                ApplicationFrameRateMode.VerticalSync,
                90,
                3,
                -1,
                3,
                -1,
                3,
                RuntimePlatform.Android,
                "VSync is platform limited and already matched.");

            Assert.That(applied.Succeeded, Is.True);
            Assert.That(applied.Changed, Is.True);
            Assert.That(applied.IsPlatformLimited, Is.True);
            Assert.That(applied.Platform, Is.EqualTo(RuntimePlatform.Android));
            Assert.That(noChange.Succeeded, Is.True);
            Assert.That(noChange.Changed, Is.False);
            Assert.That(noChange.IsPlatformLimited, Is.True);
        }

        private static ApplicationFrameRatePolicy CreatePolicy(
            ApplicationFrameRateMode mode,
            int targetFrameRate,
            int vSyncCount)
        {
            var policy = new ApplicationFrameRatePolicy();
            SetPolicyField(policy, "mode", mode);
            SetPolicyField(policy, "targetFrameRate", targetFrameRate);
            SetPolicyField(policy, "vSyncCount", vSyncCount);
            return policy;
        }

        private static void SetPolicyField(
            ApplicationFrameRatePolicy policy,
            string fieldName,
            object value)
        {
            FieldInfo field = typeof(ApplicationFrameRatePolicy).GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, "Expected serialized policy field: " + fieldName);
            field.SetValue(policy, value);
        }

        private static void SetUnityValues(int targetFrameRate, int vSyncCount)
        {
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = vSyncCount;
        }
    }
}
