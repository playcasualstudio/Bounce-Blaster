using TMPro;
using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class ASCoinsUIController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI coinsText;

        private void OnEnable()
        {
            ASGameEvents.CoinsChanged += OnCoinsChanged;
            if (UpgradeManager.Instance != null)
                OnCoinsChanged(UpgradeManager.Instance.Coins);
        }

        private void OnDisable()
        {
            ASGameEvents.CoinsChanged -= OnCoinsChanged;
        }

        private void OnCoinsChanged(int coins)
        {
            if (coinsText != null)
                coinsText.text = coins.ToString();
        }

        public void OnClickAddCoins()
        {
            if (UpgradeManager.Instance != null)
                UpgradeManager.Instance.AddCoins(10000);
        }
    }
}
