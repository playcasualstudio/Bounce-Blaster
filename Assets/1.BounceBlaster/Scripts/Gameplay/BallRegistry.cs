namespace ArcadeSurvival
{
    public static class BallRegistry
    {
        public static int ActiveBallCount { get; private set; }

        public static void Register() => ActiveBallCount++;
        public static void Unregister() => ActiveBallCount = ActiveBallCount > 0 ? ActiveBallCount - 1 : 0;
        public static void Reset() => ActiveBallCount = 0;
    }
}

