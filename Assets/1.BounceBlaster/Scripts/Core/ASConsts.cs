using UnityEngine;

namespace ArcadeSurvival
{
    public static class ASConsts
    {
        public const string PlayerPrefsCoinsKey = "AS_COINS";
        public const string PlayerPrefsFireRateLevelKey = "AS_UPG_FIRE_RATE_LVL";
        public const string PlayerPrefsFirePowerLevelKey = "AS_UPG_FIRE_POWER_LVL";

        public const string PoolIdBullet = "Bullet";
        public const string PoolIdBallLarge = "Ball_Large";
        public const string PoolIdBallMedium = "Ball_Medium";
        public const string PoolIdBallSmall = "Ball_Small";
        public const string PoolIdCoin = "Coin";
        public const string PoolIdHitFx = "HitFX";

        public const float MinFireIntervalSeconds = 0.1f;
        public const float DefaultFireIntervalSeconds = 0.5f;

        public static readonly Vector2 Gravity2D = new Vector2(0f, -9.81f);
    }
}

