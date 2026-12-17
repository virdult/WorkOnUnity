using System;
using System.Collections;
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
        private WaitForSeconds _waitInterval;
        private Coroutine _spawnRoutine;
        private float _spawnMaxX;
        private float _spawnY;
        private float _fallSpeed;
        private float _despawnY;
        private bool _isConfigured;

        private void Awake()
        {
            float halfScreenWidth = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            SpriteRenderer prefabRenderer = itemPrefab.GetComponent<SpriteRenderer>();
            float halfItemWidth = prefabRenderer.sprite.bounds.extents.x * Mathf.Abs(itemPrefab.transform.localScale.x);
            _spawnMaxX = halfScreenWidth - halfItemWidth;

            _pool = new ObjectPool<FallingItem>(CreateItem, OnTakeFromPool, OnReturnedToPool, OnDestroyItem);
            _releaseCallback = _pool.Release;
        }

        public void Configure(float spawnInterval, float spawnY, float fallSpeed, float despawnY)
        {
            _waitInterval = new WaitForSeconds(spawnInterval);
            _spawnY = spawnY;
            _fallSpeed = fallSpeed;
            _despawnY = despawnY;
            _isConfigured = true;

            if (isActiveAndEnabled)
            {
                StartSpawning();
            }
        }

        public void StopAndClear()
        {
            _isConfigured = false;
            StopSpawning();

            for (int i = _activeItems.Count - 1; i >= 0; i--)
            {
                _activeItems[i].ReturnToPool();
            }

            _pool.Clear();
        }

        private void OnEnable()
        {
            if (_isConfigured)
            {
                StartSpawning();
            }
        }

        private void OnDisable()
        {
            StopSpawning();
        }

        private void StartSpawning()
        {
            if (_spawnRoutine != null) return;
            _spawnRoutine = StartCoroutine(SpawnLoop());
        }

        private void StopSpawning()
        {
            if (_spawnRoutine == null) return;
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }

        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                yield return _waitInterval;
                SpawnOne();
            }
        }

        private void SpawnOne()
        {
            FallingItem item = _pool.Get();
            float randomX = UnityEngine.Random.Range(-_spawnMaxX, _spawnMaxX);
            item.transform.SetPositionAndRotation(new Vector3(randomX, _spawnY, 0f), Quaternion.identity);
            item.Initialize(_releaseCallback, _fallSpeed, _despawnY);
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