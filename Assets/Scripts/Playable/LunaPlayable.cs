namespace CrowdGates.Playable
{
    public static class LunaPlayable
    {
        public static void InstallGame() => Luna.Unity.Playable.InstallFullGame();

        public static void EndGame() => Luna.Unity.LifeCycle.GameEnded();
    }
}
