using UnityEngine;

namespace ArcadeSurvival
{
    [DisallowMultipleComponent]
    public sealed class PoolIdentity : MonoBehaviour
    {
        [SerializeField] private string id;
        public string Id => id;

        public void SetId(string poolId) => id = poolId;
    }
}

