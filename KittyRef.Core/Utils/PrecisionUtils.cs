using System;

namespace KittyRef.Core.Utils
{
    public static class PrecisionUtils
    {
        /// <summary>
        /// The default epsilon for all <see cref="float"/> values.
        /// </summary>
        public const float FLOAT_EPSILON = 1e-3f;

        /// <summary>
        /// The default epsilon for all <see cref="double"/> values.
        /// </summary>
        public const double DOUBLE_EPSILON = 1e-7;

        /// <summary>
        /// Computes whether two values are equal within an acceptable difference.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <param name="acceptableDifference">The acceptable difference. Defaults to <see cref="FLOAT_EPSILON"/>.</param>
        /// <returns>Whether <paramref name="value1"/> and <paramref name="value2"/> are almost equal.</returns>
        public static bool AlmostEquals(float value1, float value2, float acceptableDifference = FLOAT_EPSILON) => Math.Abs(value1 - value2) <= acceptableDifference;

        /// <summary>
        /// Computes whether two values are equal within an acceptable difference.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <param name="acceptableDifference">The acceptable difference. Defaults to <see cref="DOUBLE_EPSILON"/>.</param>
        /// <returns>Whether <paramref name="value1"/> and <paramref name="value2"/> are almost equal.</returns>
        public static bool AlmostEquals(double value1, double value2, double acceptableDifference = DOUBLE_EPSILON) => Math.Abs(value1 - value2) <= acceptableDifference;
    }
}
