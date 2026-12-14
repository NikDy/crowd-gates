using UnityEngine;

namespace CrowdGates.Crowds
{
    /// <summary>
    /// Golden-angle spiral formation: uniform density for any crowd size,
    /// without row/grid artifacts. Pure math, safe to unit test.
    /// </summary>
    public static class CrowdFormation
    {
        private const float GoldenAngle = 2.39996323f;

        public static Vector3 Slot(int index, float spacing)
        {
            var distance = spacing * Mathf.Sqrt(index);
            var angle = index * GoldenAngle;
            return new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
        }

        public static float Radius(int count, float spacing)
        {
            return spacing * Mathf.Sqrt(Mathf.Max(0, count));
        }
    }
}