using Matth.SDF;

namespace Matth.Test
{
    public class MathConstantsTests
    {
        [Test]
        public void ApproximatelyZero_WithZero_ReturnsTrue()
        {
            Assert.That(MathConstants.ApproximatelyZero(0f), Is.True);
        }

        [Test]
        public void ApproximatelyZero_WithVerySmallPositive_ReturnsTrue()
        {
            Assert.That(MathConstants.ApproximatelyZero(1e-7f), Is.True);
            Assert.That(MathConstants.ApproximatelyZero(1e-8f), Is.True);
        }

        [Test]
        public void ApproximatelyZero_WithVerySmallNegative_ReturnsTrue()
        {
            Assert.That(MathConstants.ApproximatelyZero(-1e-7f), Is.True);
            Assert.That(MathConstants.ApproximatelyZero(-1e-8f), Is.True);
        }

        [Test]
        public void ApproximatelyZero_WithLargeValue_ReturnsFalse()
        {
            Assert.That(MathConstants.ApproximatelyZero(1f), Is.False);
            Assert.That(MathConstants.ApproximatelyZero(-1f), Is.False);
            Assert.That(MathConstants.ApproximatelyZero(0.1f), Is.False);
        }

        [Test]
        public void ApproximatelyZero_WithCustomEpsilon_WorksCorrectly()
        {
            Assert.That(MathConstants.ApproximatelyZero(0.05f, 0.1f), Is.True);
            Assert.That(MathConstants.ApproximatelyZero(0.15f, 0.1f), Is.False);
        }

        [Test]
        public void ApproximatelyEqual_WithEqualValues_ReturnsTrue()
        {
            Assert.That(MathConstants.ApproximatelyEqual(1f, 1f), Is.True);
            Assert.That(MathConstants.ApproximatelyEqual(0f, 0f), Is.True);
            Assert.That(MathConstants.ApproximatelyEqual(-5f, -5f), Is.True);
        }

        [Test]
        public void ApproximatelyEqual_WithVeryCloseValues_ReturnsTrue()
        {
            Assert.That(MathConstants.ApproximatelyEqual(1f, 1f + 1e-7f), Is.True);
            Assert.That(MathConstants.ApproximatelyEqual(1f, 1f - 1e-7f), Is.True);
        }

        [Test]
        public void ApproximatelyEqual_WithDifferentValues_ReturnsFalse()
        {
            Assert.That(MathConstants.ApproximatelyEqual(1f, 2f), Is.False);
            Assert.That(MathConstants.ApproximatelyEqual(0f, 1f), Is.False);
            Assert.That(MathConstants.ApproximatelyEqual(-1f, 1f), Is.False);
        }

        [Test]
        public void ApproximatelyEqual_WithCustomEpsilon_WorksCorrectly()
        {
            Assert.That(MathConstants.ApproximatelyEqual(1f, 1.05f, 0.1f), Is.True);
            Assert.That(MathConstants.ApproximatelyEqual(1f, 1.15f, 0.1f), Is.False);
        }
    }
}
