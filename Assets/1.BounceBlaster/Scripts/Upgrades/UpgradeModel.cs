using System;
using UnityEngine;

namespace ArcadeSurvival
{
    [Serializable]
    public sealed class UpgradeModel
    {
        [Header("Fire Rate")]
        [Tooltip("Level 0 means no upgrades.")]
        public int fireRateLevel;

        [Tooltip("Seconds between shots at level 0.")]
        public float baseFireInterval = ASConsts.DefaultFireIntervalSeconds;

        [Tooltip("Seconds subtracted per level (clamped by MinFireIntervalSeconds).")]
        public float fireIntervalDeltaPerLevel = 0.05f;

        [Header("Fire Power")]
        [Tooltip("Level 0 means no upgrades.")]
        public int firePowerLevel;

        [Tooltip("Bullet damage at level 0.")]
        public int baseDamage = 1;

        [Tooltip("Damage added per level.")]
        public int damageDeltaPerLevel = 1;

        public float CurrentFireInterval =>
            Mathf.Max(ASConsts.MinFireIntervalSeconds, baseFireInterval - fireRateLevel * fireIntervalDeltaPerLevel);

        public int CurrentDamage => Mathf.Max(1, baseDamage + firePowerLevel * damageDeltaPerLevel);
    }
}

