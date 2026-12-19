using System;
using UnityEngine;
using UnityEngine.Pool;

namespace Project.Gameplay
{
    public sealed class ParticleBurstPool : MonoBehaviour
    {
        [SerializeField] private ParticleBurst burstPrefab;

        private ObjectPool<ParticleBurst> _pool;
        private Action<ParticleBurst> _releaseCallback;

        private void Awake()
        {
            _pool = new ObjectPool<ParticleBurst>(CreateBurst, OnTakeFromPool, OnReturnedToPool, OnDestroyBurst);
            _releaseCallback = _pool.Release;
        }

        public void Play(Vector3 position, Color color, int count)
        {
            if (burstPrefab == null || count <= 0) return;

            ParticleBurst burst = _pool.Get();
            burst.Play(position, color, count, _releaseCallback);
        }

        private ParticleBurst CreateBurst() => Instantiate(burstPrefab, transform);

        private void OnTakeFromPool(ParticleBurst burst) => burst.gameObject.SetActive(true);

        private void OnReturnedToPool(ParticleBurst burst) => burst.gameObject.SetActive(false);

        private void OnDestroyBurst(ParticleBurst burst) => Destroy(burst.gameObject);
    }
}