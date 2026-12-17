using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Project.Gameplay
{
    public sealed class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private FallingItem itemPrefab;
        [SerializeField] private float spawnInterval = 1.5f;
        [SerializeField] private float spawnY = 5.5f;

        private ObjectPool<FallingItem> _pool;
        private Action<FallingItem> _releaseCallback;
        private WaitForSeconds _waitInterval;
        private Coroutine _spawnRoutine;
        private float _spawnMaxX;

        private void Awake()
        {
            float halfScreenWidth = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            SpriteRenderer prefabRenderer = itemPrefab.GetComponent<SpriteRenderer>();
            float halfItemWidth = prefabRenderer.sprite.bounds.extents.x * Mathf.Abs(itemPrefab.transform.localScale.x);
            _spawnMaxX = halfScreenWidth - halfItemWidth;

            _waitInterval = new WaitForSeconds(spawnInterval);
            _pool = new ObjectPool<FallingItem>(CreateItem, OnTakeFromPool, OnReturnedToPool);
            _releaseCallback = _pool.Release;
        }

        private void OnEnable()
        {
            _spawnRoutine = StartCoroutine(SpawnLoop());
        }

        private void OnDisable()
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
                _spawnRoutine = null;
            }
        }

        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                SpawnOne();
                yield return _waitInterval;
            }
        }

        private void SpawnOne()
        {
            FallingItem item = _pool.Get();
            float randomX = UnityEngine.Random.Range(-_spawnMaxX, _spawnMaxX);
            item.transform.SetPositionAndRotation(new Vector3(randomX, spawnY, 0f), Quaternion.identity);
            item.Initialize(_releaseCallback);
        }

        private FallingItem CreateItem() => Instantiate(itemPrefab, transform);
        private void OnTakeFromPool(FallingItem item) => item.gameObject.SetActive(true);
        private void OnReturnedToPool(FallingItem item) => item.gameObject.SetActive(false);
    }
}