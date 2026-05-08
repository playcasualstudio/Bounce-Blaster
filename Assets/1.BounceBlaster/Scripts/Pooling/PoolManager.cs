using System.Collections.Generic;
using UnityEngine;

namespace ArcadeSurvival
{
    public interface IPoolable
    {
        void OnSpawned();
        void OnDespawned();
    }

    [DisallowMultipleComponent]
    public sealed class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }

        [System.Serializable]
        public sealed class Pool
        {
            public string id;
            public GameObject prefab;
            public int prewarmCount = 16;
            public Transform container;
        }

        [SerializeField] private List<Pool> pools = new List<Pool>();

        private readonly Dictionary<string, Queue<GameObject>> _inactive = new Dictionary<string, Queue<GameObject>>(64);
        private readonly Dictionary<string, Pool> _poolById = new Dictionary<string, Pool>(64);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            foreach (var p in pools)
            {
                if (p == null || string.IsNullOrWhiteSpace(p.id) || p.prefab == null) continue;
                if (_poolById.ContainsKey(p.id)) continue;
                _poolById.Add(p.id, p);
                _inactive[p.id] = new Queue<GameObject>(Mathf.Max(1, p.prewarmCount));
            }

            foreach (var id in _poolById.Keys)
                Prewarm(id, _poolById[id].prewarmCount);
        }

        private void Prewarm(string id, int count)
        {
            if (count <= 0) return;
            for (int i = 0; i < count; i++)
            {
                var go = CreateNew(id);
                Despawn(go);
            }
        }

        private GameObject CreateNew(string id)
        {
            if (!_poolById.TryGetValue(id, out var p))
            {
                Debug.LogError($"[PoolManager] Missing pool id '{id}'.");
                return null;
            }

            var parent = p.container != null ? p.container : transform;
            var go = Instantiate(p.prefab, parent);
            var ident = go.GetComponent<PoolIdentity>();
            if (ident == null) ident = go.AddComponent<PoolIdentity>();
            ident.SetId(id);

            go.name = $"{p.prefab.name} (Pool:{id})";
            go.SetActive(false);
            return go;
        }

        public GameObject Spawn(string id, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (!_poolById.ContainsKey(id))
            {
                Debug.LogError($"[PoolManager] Spawn failed, unknown id '{id}'.");
                return null;
            }

            GameObject go = null;
            var q = _inactive[id];
            while (q.Count > 0 && go == null)
                go = q.Dequeue();

            if (go == null)
                go = CreateNew(id);

            if (go == null) return null;

            if (parent != null)
                go.transform.SetParent(parent, worldPositionStays: false);
            else if (_poolById[id].container != null)
                go.transform.SetParent(_poolById[id].container, worldPositionStays: false);
            else
                go.transform.SetParent(transform, worldPositionStays: false);

            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);

            var poolable = go.GetComponent<IPoolable>();
            poolable?.OnSpawned();

            return go;
        }

        public T Spawn<T>(string id, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            var go = Spawn(id, position, rotation, parent);
            return go != null ? go.GetComponent<T>() : null;
        }

        public void Despawn(GameObject go)
        {
            if (go == null) return;

            var ident = go.GetComponent<PoolIdentity>();
            var poolId = ident != null ? ident.Id : null;
            if (string.IsNullOrEmpty(poolId) || !_inactive.ContainsKey(poolId))
            {
                Destroy(go);
                return;
            }

            var poolable = go.GetComponent<IPoolable>();
            poolable?.OnDespawned();

            go.SetActive(false);

            var container = _poolById[poolId].container != null ? _poolById[poolId].container : transform;
            go.transform.SetParent(container, worldPositionStays: false);

            _inactive[poolId].Enqueue(go);
        }
    }
}

