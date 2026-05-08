using UnityEngine;

namespace ArcadeSurvival
{
    public static class SaveService
    {
        public static int LoadCoins() => PlayerPrefs.GetInt(ASConsts.PlayerPrefsCoinsKey, 0);

        public static void SaveCoins(int coins)
        {
            PlayerPrefs.SetInt(ASConsts.PlayerPrefsCoinsKey, Mathf.Max(0, coins));
            PlayerPrefs.Save();
        }

        public static int LoadFireRateLevel() => PlayerPrefs.GetInt(ASConsts.PlayerPrefsFireRateLevelKey, 0);
        public static int LoadFirePowerLevel() => PlayerPrefs.GetInt(ASConsts.PlayerPrefsFirePowerLevelKey, 0);

        public static void SaveFireRateLevel(int level)
        {
            PlayerPrefs.SetInt(ASConsts.PlayerPrefsFireRateLevelKey, Mathf.Max(0, level));
            PlayerPrefs.Save();
        }

        public static void SaveFirePowerLevel(int level)
        {
            PlayerPrefs.SetInt(ASConsts.PlayerPrefsFirePowerLevelKey, Mathf.Max(0, level));
            PlayerPrefs.Save();
        }
    }
}

