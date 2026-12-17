using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Project.Gameplay
{
    public sealed class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Obstacle obstaclePrefab;
        [SerializeField] private float spawnInterval = 3.5f;
        [SerializeField] private float spawnY = 5.5f;

        private ObjectPool<Obstacle> _pool;
        private Action<Obstacle> _releaseCallback;
        private WaitForSeconds _waitInterval;
        private Coroutine _spawnRoutine;
        private float _spawnMaxX;

        private void Awake()
        {
            float halfScreenWidth = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            SpriteRenderer prefabRenderer = obstaclePrefab.GetComponent<SpriteRenderer>();
            float halfItemWidth = prefabRenderer.sprite.bounds.extents.x * Mathf.Abs(obstaclePrefab.transform.localScale.x);
            _spawnMaxX = halfScreenWidth - halfItemWidth;

            _waitInterval = new WaitForSeconds(spawnInterval);
            _pool = new ObjectPool<Obstacle>(CreateObstacle, OnTakeFromPool, OnReturnedToPool);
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
            Obstacle item = _pool.Get();
            float randomX = UnityEngine.Random.Range(-_spawnMaxX, _spawnMaxX);
            item.transform.SetPositionAndRotation(new Vector3(randomX, spawnY, 0f), Quaternion.identity);
            item.Initialize(_releaseCallback);
        }

        private Obstacle CreateObstacle() => Instantiate(obstaclePrefab, transform);
        private void OnTakeFromPool(Obstacle item) => item.gameObject.SetActive(true);
        private void OnReturnedToPool(Obstacle item) => item.gameObject.SetActive(false);
    }
}