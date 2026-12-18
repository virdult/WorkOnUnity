using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Project.Gameplay
{
    public sealed class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private FallingItem itemPrefab;

        private readonly List<FallingItem> _activeItems = new();
        private ObjectPool<FallingItem> _pool;
        private Action<FallingItem> _releaseCallback;
        private Action<FallingItem> _onItemSpawned;
        private Func<float> _getSpeedMultiplier;
        private float _halfScreenWidth;
        private float _spawnInterval;
        private float _spawnTimer;
        private float _spawnY;
        private float _baseFallSpeed;
        private float _despawnY;
        private bool _isSpawning;

        public int ActiveCount => _activeItems.Count;

        private void Awake()
        {
            _halfScreenWidth = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            _pool = new ObjectPool<FallingItem>(CreateItem, OnTakeFromPool, OnReturnedToPool, OnDestroyItem);
            _releaseCallback = _pool.Release;
        }

        public void Configure(
            float spawnInterval,
            float spawnY,
            float baseFallSpeed,
            float despawnY,
            Func<float> getSpeedMultiplier,
            Action<FallingItem> onItemSpawned = null)
        {
            _spawnInterval = Mathf.Max(0.05f, spawnInterval);
            _spawnTimer = _spawnInterval;
            _spawnY = spawnY;
            _baseFallSpeed = baseFallSpeed;
            _despawnY = despawnY;
            _getSpeedMultiplier = getSpeedMultiplier;
            _onItemSpawned = onItemSpawned;
            _isSpawning = true;
        }

        public void StopSpawning()
        {
            _isSpawning = false;
        }

        public void StopAndClear()
        {
            _isSpawning = false;

            for (int i = _activeItems.Count - 1; i >= 0; i--)
            {
                _activeItems[i].ReturnToPool();
            }

            _pool.Clear();
        }

        private void Update()
        {
            if (!_isSpawning) return;

            float multiplier = _getSpeedMultiplier != null ? _getSpeedMultiplier() : 1f;
            _spawnTimer -= Time.deltaTime * multiplier;

            if (_spawnTimer <= 0f)
            {
                _spawnTimer += _spawnInterval;
                SpawnOne();
            }
        }

        private void SpawnOne()
        {
            FallingItem item = _pool.Get();
            item.Initialize(_releaseCallback, _baseFallSpeed, _despawnY, _getSpeedMultiplier);
            item.transform.rotation = Quaternion.identity;

            _onItemSpawned?.Invoke(item);

            float halfItemWidth = item.SpriteRenderer.bounds.extents.x;
            float maxX = Mathf.Max(0f, _halfScreenWidth - halfItemWidth);
            float randomX = UnityEngine.Random.Range(-maxX, maxX);
            item.transform.position = new Vector3(randomX, _spawnY, 0f);
        }

        private FallingItem CreateItem() => Instantiate(itemPrefab, transform);

        private void OnTakeFromPool(FallingItem item)
        {
            _activeItems.Add(item);
            item.gameObject.SetActive(true);
        }

        private void OnReturnedToPool(FallingItem item)
        {
            _activeItems.Remove(item);
            item.gameObject.SetActive(false);
        }

        private void OnDestroyItem(FallingItem item)
        {
            Destroy(item.gameObject);
        }
    }
}