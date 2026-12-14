using CrowdGates.Track;
using NUnit.Framework;

namespace CrowdGates.Tests
{
    public sealed class GateEffectTests
    {
        [TestCase(GateOperation.Add, 10, 5, 15)]
        [TestCase(GateOperation.Multiply, 3, 15, 45)]
        [TestCase(GateOperation.Subtract, 5, 12, 7)]
        [TestCase(GateOperation.Subtract, 20, 12, 0)]
        public void ApplyTo_ChangesCount(GateOperation operation, int value, int count, int expected)
        {
            Assert.AreEqual(expected, new GateEffect(operation, value).ApplyTo(count));
        }

        [TestCase(GateOperation.Add, 10, "+10")]
        [TestCase(GateOperation.Subtract, 5, "-5")]
        [TestCase(GateOperation.Multiply, 2, "X2")]
        public void Label_ShowsOperationAndValue(GateOperation operation, int value, string expected)
        {
            Assert.AreEqual(expected, new GateEffect(operation, value).Label);
        }

        [Test]
        public void OnlySubtractIsHarmful()
        {
            Assert.IsTrue(new GateEffect(GateOperation.Add, 1).IsHelpful);
            Assert.IsTrue(new GateEffect(GateOperation.Multiply, 2).IsHelpful);
            Assert.IsFalse(new GateEffect(GateOperation.Subtract, 1).IsHelpful);
        }
    }
}
