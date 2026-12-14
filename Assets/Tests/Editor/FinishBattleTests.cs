using CrowdGates.Track;
using NUnit.Framework;

namespace CrowdGates.Tests
{
    public sealed class FinishBattleTests
    {
        [TestCase(10, 10, 40, 1)]
        [TestCase(100, 60, 40, 1)]
        [TestCase(200, 200, 40, 5)]
        [TestCase(5, 5, 40, 1)]
        [TestCase(0, 10, 40, 1)]
        public void CasualtiesPerExchange_ScalesWithSmallerCrowd(int player, int enemies, int exchanges, int expected)
        {
            Assert.AreEqual(expected, FinishBattle.CasualtiesPerExchange(player, enemies, exchanges));
        }

        [TestCase(10, 10, 0)]
        [TestCase(10, 10, -5)]
        public void CasualtiesPerExchange_NeverZeroOrNegative(int player, int enemies, int exchanges)
        {
            Assert.GreaterOrEqual(FinishBattle.CasualtiesPerExchange(player, enemies, exchanges), 1);
        }
    }
}