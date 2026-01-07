using System;

namespace Matth.SDF
{
    public static class MathConstants
    {
        public const float Epsilon = 1e-6f;
        public const float Tau = MathF.PI * 2f;

        public static bool ApproximatelyZero(float value, float epsilon = Epsilon)
        {
            return Math.Abs(value) < epsilon;
        }

        public static bool ApproximatelyEqual(float a, float b, float epsilon = Epsilon)
        {
            return Math.Abs(a - b) < epsilon;
        }
    }
}
