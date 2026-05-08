using System;

namespace ArcadeSurvival
{
    public static class ASGameEvents
    {
        public static event Action<int> CoinsChanged;
        public static event Action<BallData> OnBallDestroyed;
        public static event Action GameStarted;
        public static event Action GameOver;
        public static event Action PlayerRevived;
        public static event Action ShopOpened;
        public static event Action ShopClosed;
        public static event Action GamePaused;
        public static event Action GameResumed;

        public static void RaiseCoinsChanged(int coins) => CoinsChanged?.Invoke(coins);
        public static void RaiseOnBallDestroyed(BallData data) => OnBallDestroyed?.Invoke(data);
        public static void RaiseGameStarted() => GameStarted?.Invoke();
        public static void RaiseGoMenu() => GameStarted?.Invoke();
        public static void RaiseGameOver() => GameOver?.Invoke();
        public static void RaisePlayerRevived() => PlayerRevived?.Invoke();
        public static void RaiseShopOpened() => ShopOpened?.Invoke();
        public static void RaiseShopClosed() => ShopClosed?.Invoke();
        public static void RaiseGamePaused() => GamePaused?.Invoke();
        public static void RaiseGameResumed() => GameResumed?.Invoke();
    }

    public readonly struct BallData
    {
        public readonly BallSize Size;

        public BallData(BallSize size)
        {
            Size = size;
        }
    }
}

