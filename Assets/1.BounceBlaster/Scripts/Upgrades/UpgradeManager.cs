using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class UpgradeManager : MonoBehaviour
    {
        public static UpgradeManager Instance { get; private set; }

        [Header("Tuning")]
        [SerializeField] private int baseFireRateUpgradeCost = 25;
        [SerializeField] private int baseFirePowerUpgradeCost = 25;
        [SerializeField] private float costGrowth = 1.35f;

        public UpgradeModel Model { get; private set; } = new UpgradeModel();

        private int _coins;
        public int Coins => _coins;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _coins = SaveService.LoadCoins();
            Model.fireRateLevel = SaveService.LoadFireRateLevel();
            Model.firePowerLevel = SaveService.LoadFirePowerLevel();

            ASGameEvents.RaiseCoinsChanged(_coins);
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            _coins += amount;
            SaveService.SaveCoins(_coins);
            ASGameEvents.RaiseCoinsChanged(_coins);
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (_coins < amount) return false;
            _coins -= amount;
            SaveService.SaveCoins(_coins);
            ASGameEvents.RaiseCoinsChanged(_coins);
            return true;
        }

        public int GetFireRateUpgradeCost() =>
            Mathf.CeilToInt(baseFireRateUpgradeCost * Mathf.Pow(costGrowth, Model.fireRateLevel));

        public int GetFirePowerUpgradeCost() =>
            Mathf.CeilToInt(baseFirePowerUpgradeCost * Mathf.Pow(costGrowth, Model.firePowerLevel));

        public bool TryUpgradeFireRate()
        {
            int cost = GetFireRateUpgradeCost();
            if (!TrySpendCoins(cost)) return false;
            Model.fireRateLevel++;
            SaveService.SaveFireRateLevel(Model.fireRateLevel);
            return true;
        }

        public bool TryUpgradeFirePower()
        {
            int cost = GetFirePowerUpgradeCost();
            if (!TrySpendCoins(cost)) return false;
            Model.firePowerLevel++;
            SaveService.SaveFirePowerLevel(Model.firePowerLevel);
            return true;
        }
    }
}

