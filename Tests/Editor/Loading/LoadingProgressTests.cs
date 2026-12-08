using System;
using Immersive.Framework.Loading;
using NUnit.Framework;

namespace Immersive.Framework.Loading.Tests
{
    public sealed class LoadingProgressTests
    {
        [TestCase(0f)]
        [TestCase(0.25f)]
        [TestCase(0.5f)]
        [TestCase(1f)]
        public void ConstructorAcceptsInclusiveNormalizedRange(float value)
        {
            var progress = new LoadingProgress(value);

            Assert.That(progress.NormalizedValue, Is.EqualTo(value));
            Assert.That(progress.PercentRounded, Is.EqualTo((int)Math.Round(value * 100f, MidpointRounding.AwayFromZero)));
        }

        [Test]
        public void ConstructorRejectsOutOfRangeAndNonFiniteValues()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new LoadingProgress(-0.001f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LoadingProgress(1.001f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LoadingProgress(float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LoadingProgress(float.PositiveInfinity));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LoadingProgress(float.NegativeInfinity));
        }

        [TestCase(0f, 0f, 0)]
        [TestCase(12.5f, 0.125f, 13)]
        [TestCase(50f, 0.5f, 50)]
        [TestCase(99.5f, 0.995f, 100)]
        [TestCase(100f, 1f, 100)]
        public void FromPercentNormalizesAndRoundsAwayFromZero(float percent, float normalized, int rounded)
        {
            LoadingProgress progress = LoadingProgress.FromPercent(percent);

            Assert.That(progress.NormalizedValue, Is.EqualTo(normalized).Within(0.000001f));
            Assert.That(progress.PercentRounded, Is.EqualTo(rounded));
        }

        [Test]
        public void FromPercentRejectsOutOfRangeAndNonFiniteValues()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LoadingProgress.FromPercent(-0.01f));
            Assert.Throws<ArgumentOutOfRangeException>(() => LoadingProgress.FromPercent(100.01f));
            Assert.Throws<ArgumentOutOfRangeException>(() => LoadingProgress.FromPercent(float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => LoadingProgress.FromPercent(float.PositiveInfinity));
        }

        [Test]
        public void DefaultAndNamedValuesHaveExplicitCompletionSemantics()
        {
            LoadingProgress defaultProgress = default;

            Assert.That(defaultProgress, Is.EqualTo(LoadingProgress.Zero));
            Assert.That(defaultProgress.IsComplete, Is.False);
            Assert.That(LoadingProgress.Zero.IsComplete, Is.False);
            Assert.That(LoadingProgress.Complete.IsComplete, Is.True);
        }

        [Test]
        public void ValueEqualityAndHashCodeUseNormalizedValue()
        {
            LoadingProgress left = LoadingProgress.FromNormalized(0.75f);
            LoadingProgress same = new LoadingProgress(0.75f);
            LoadingProgress different = new LoadingProgress(0.5f);

            Assert.That(left, Is.EqualTo(same));
            Assert.That(left.GetHashCode(), Is.EqualTo(same.GetHashCode()));
            Assert.That(left, Is.Not.EqualTo(different));
            Assert.That(left == same, Is.True);
            Assert.That(left != different, Is.True);
        }
    }
}