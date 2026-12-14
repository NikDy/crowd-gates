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
            Assert.AreEqual(Vector3.zero, CrowdFormation.Slot(0, Spacing));
        }

        [Test]
        public void Slots_DoNotOverlap()
        {
            const int count = 150;
            var minimumGap = float.MaxValue;

            for (var i = 0; i < count; i++)
                for (var j = i + 1; j < count; j++)
                    minimumGap = Mathf.Min(minimumGap, Vector3.Distance(CrowdFormation.Slot(i, Spacing), CrowdFormation.Slot(j, Spacing)));

            Assert.Greater(minimumGap, Spacing * 0.8f);
        }

        [Test]
        public void Slots_StayInsideRadiusOfWholeCrowd()
        {
            const int count = 100;
            var radius = CrowdFormation.Radius(count, Spacing);

            for (var i = 0; i < count; i++)
                Assert.LessOrEqual(CrowdFormation.Slot(i, Spacing).magnitude, radius);
        }

        [Test]
        public void Radius_GrowsWithCount()
        {
            Assert.Greater(CrowdFormation.Radius(40, Spacing), CrowdFormation.Radius(10, Spacing));
            Assert.AreEqual(0f, CrowdFormation.Radius(0, Spacing));
        }
    }
}