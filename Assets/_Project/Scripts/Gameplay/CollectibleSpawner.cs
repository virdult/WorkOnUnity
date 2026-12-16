using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Project.Gameplay
{
    public sealed class CollectibleSpawner : MonoBehaviour
    {
        [SerializeField] private Collectible collectiblePrefab;
        [SerializeField] private float spawnInterval = 1.5f;
        [SerializeField] private float spawnY = 5.5f;

        private ObjectPool<Collectible> _pool;
        private Action<Collectible> _releaseCallback;
        private WaitForSeconds _waitInterval;
        private Coroutine _spawnRoutine;
        private float _spawnMaxX;

        private void Awake()
        {
            float halfScreenWidth = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            SpriteRenderer prefabRenderer = collectiblePrefab.GetComponent<SpriteRenderer>();
            float halfItemWidth = prefabRenderer.sprite.bounds.extents.x * Mathf.Abs(collectiblePrefab.transform.localScale.x);
            _spawnMaxX = halfScreenWidth - halfItemWidth;

            _waitInterval = new WaitForSeconds(spawnInterval);
            _pool = new ObjectPool<Collectible>(CreateCollectible, OnTakeFromPool, OnReturnedToPool);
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
            Collectible item = _pool.Get();
            float randomX = UnityEngine.Random.Range(-_spawnMaxX, _spawnMaxX);
            item.transform.SetPositionAndRotation(new Vector3(randomX, spawnY, 0f), Quaternion.identity);
            item.Initialize(_releaseCallback);
        }

        private Collectible CreateCollectible() => Instantiate(collectiblePrefab, transform);
        private void OnTakeFromPool(Collectible item) => item.gameObject.SetActive(true);
        private void OnReturnedToPool(Collectible item) => item.gameObject.SetActive(false);
    }
}