// parents: @.frostline/graph/m-widget-geometry.xml
using UnityEngine;

namespace FlexVerse
{
    /// <summary>
    /// Matrix math that does not depend on engine-only members. RimWorld 1.7
    /// (Waylith / UnityStubs) ships Matrix4x4.inverse and .transpose but no
    /// .determinant, and on it .inverse silently ignores a failed inversion —
    /// so callers must guard with Determinant before inverting. The full 4x4
    /// expansion assumes nothing about which matrices FlexVerse builds.
    /// </summary>
    internal static class MatrixMath
    {
        public static float Determinant(in Matrix4x4 m)
        {
            float s0 = m.m00 * m.m11 - m.m10 * m.m01,
                s1 = m.m00 * m.m12 - m.m10 * m.m02,
                s2 = m.m00 * m.m13 - m.m10 * m.m03,
                s3 = m.m01 * m.m12 - m.m11 * m.m02,
                s4 = m.m01 * m.m13 - m.m11 * m.m03,
                s5 = m.m02 * m.m13 - m.m12 * m.m03;
            float c5 = m.m22 * m.m33 - m.m32 * m.m23,
                c4 = m.m21 * m.m33 - m.m31 * m.m23,
                c3 = m.m21 * m.m32 - m.m31 * m.m22,
                c2 = m.m20 * m.m33 - m.m30 * m.m23,
                c1 = m.m20 * m.m32 - m.m30 * m.m22,
                c0 = m.m20 * m.m31 - m.m30 * m.m21;
            return s0 * c5 - s1 * c4 + s2 * c3 + s3 * c2 - s4 * c1 + s5 * c0;
        }

        /// <summary>True when the matrix has a usable inverse.</summary>
        public static bool Invertible(in Matrix4x4 matrix, out float determinant)
        {
            determinant = Determinant(matrix);
            return !float.IsNaN(determinant) && !float.IsInfinity(determinant) && determinant != 0f;
        }
    }
}
