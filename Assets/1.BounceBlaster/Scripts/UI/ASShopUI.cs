using TMPro;
using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class ASShopUI : MonoBehaviour
    {
        [Header("Labels (optional)")]
        [SerializeField] private TextMeshProUGUI fireRateLevelText;
        [SerializeField] private TextMeshProUGUI fireRateCostText;
        [SerializeField] private TextMeshProUGUI firePowerLevelText;
        [SerializeField] private TextMeshProUGUI firePowerCostText;

        private void OnEnable()
        {
            ASGameEvents.CoinsChanged += OnCoinsChanged;
            Refresh();
        }

        private void OnDisable()
        {
            ASGameEvents.CoinsChanged -= OnCoinsChanged;
        }

        private void OnCoinsChanged(int _)
        {
            Refresh();
        }

        public void Refresh()
        {
            if (UpgradeManager.Instance == null) return;
            var m = UpgradeManager.Instance.Model;

            if (fireRateLevelText != null) fireRateLevelText.text = $"Lv {m.fireRateLevel + 1}";
            if (fireRateCostText != null) fireRateCostText.text = UpgradeManager.Instance.GetFireRateUpgradeCost().ToString();

            if (firePowerLevelText != null) firePowerLevelText.text = $"Lv {m.firePowerLevel + 1}";
            if (firePowerCostText != null) firePowerCostText.text = UpgradeManager.Instance.GetFirePowerUpgradeCost().ToString();
        }

        public void OnClickUpgradeFireRate()
        {
            if (UpgradeManager.Instance == null) return;
            UpgradeManager.Instance.TryUpgradeFireRate();
            Refresh();
        }

        public void OnClickUpgradeFirePower()
        {
            if (UpgradeManager.Instance == null) return;
            UpgradeManager.Instance.TryUpgradeFirePower();
            Refresh();
        }

        public void OnClickBackToMenu()
        {
            ASGameManager.Instance?.CloseShopToMenu();
        }
    }
}

