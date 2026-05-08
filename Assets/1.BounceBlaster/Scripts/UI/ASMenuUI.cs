using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class ASMenuUI : MonoBehaviour
    {
        public void OnClickStart()
        {
            ASGameManager.Instance?.StartGame();
        }

        public void OnClickOpenShop()
        {
            ASGameManager.Instance?.OpenShop();
        }

        public void GetCoinsReward()
        {
            AdsManager.Instance.ShowRewarded(() =>
            {
                UpgradeManager.Instance?.AddCoins(500);
            });
        }
    }
}