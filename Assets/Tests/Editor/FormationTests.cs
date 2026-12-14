using CrowdGates.Crowds;
using NUnit.Framework;
using UnityEngine;

namespace CrowdGates.Tests
{
    public sealed class FormationTests
    {
        private const float Spacing = 0.34f;

        [Test]
        public void FirstSlot_IsCrowdCenter()
        {
            Assert.AreEqual(Vector3.zero, Crowd.FormationSlot(0, Spacing));
        }

        [Test]
        public void Slots_DoNotOverlap()
        {
            const int count = 150;
            var minimumGap = float.MaxValue;

            for (var i = 0; i < count; i++)
                for (var j = i + 1; j < count; j++)
                    minimumGap = Mathf.Min(minimumGap, Vector3.Distance(Crowd.FormationSlot(i, Spacing), Crowd.FormationSlot(j, Spacing)));

            Assert.Greater(minimumGap, Spacing * 0.8f);
        }

        [Test]
        public void Slots_StayInsideRadiusOfWholeCrowd()
        {
            const int count = 100;
            var radius = Spacing * Mathf.Sqrt(count);

            for (var i = 0; i < count; i++)
                Assert.LessOrEqual(Crowd.FormationSlot(i, Spacing).magnitude, radius);
        }
    }
}
