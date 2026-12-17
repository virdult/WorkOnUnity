using Project.Gameplay;
using Project.UI;
using UnityEngine;

namespace Project.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private TextAsset configJson;
        [SerializeField] private PlayerCollector playerCollector;
        [SerializeField] private ItemSpawner collectibleSpawner;
        [SerializeField] private ItemSpawner obstacleSpawner;
        [SerializeField] private CounterView scoreView;
        [SerializeField] private CounterView healthView;

        private GameConfig _config;
        private ScoreModel _scoreModel;
        private HealthModel _healthModel;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _config = JsonUtility.FromJson<GameConfig>(configJson.text);
            _scoreModel = new ScoreModel();
            _healthModel = new HealthModel(_config.startingHealth);
        }

        private void OnEnable()
        {
            playerCollector.OnItemCollected += HandleItemCollected;
            _scoreModel.OnScoreChanged += scoreView.SetValue;

            playerCollector.OnObstacleHit += HandleObstacleHit;
            _healthModel.OnHealthChanged += healthView.SetValue;
            _healthModel.OnDied += HandlePlayerDied;
        }

        private void Start()
        {
            playerCollector.Configure(
                _config.player.smoothTime,
                _config.player.maxSpeed,
                _config.player.tiltFactor
            );

            collectibleSpawner.Configure(
                _config.collectibleSpawner.spawnInterval,
                _config.collectibleSpawner.spawnY,
                _config.collectible.fallSpeed,
                _config.collectible.despawnY
            );

            obstacleSpawner.Configure(
                _config.obstacleSpawner.spawnInterval,
                _config.obstacleSpawner.spawnY,
                _config.obstacle.fallSpeed,
                _config.obstacle.despawnY
            );

            scoreView.SetValue(_scoreModel.CurrentScore);
            healthView.SetValue(_healthModel.CurrentHealth);
        }

        private void OnDisable()
        {
            playerCollector.OnItemCollected -= HandleItemCollected;
            _scoreModel.OnScoreChanged -= scoreView.SetValue;

            playerCollector.OnObstacleHit -= HandleObstacleHit;
            _healthModel.OnHealthChanged -= healthView.SetValue;
            _healthModel.OnDied -= HandlePlayerDied;
        }

        private void HandleItemCollected() => _scoreModel.AddScore(_config.collectible.pointValue);
        private void HandleObstacleHit() => _healthModel.TakeDamage(_config.obstacle.damage);

        private void HandlePlayerDied()
        {
            playerCollector.enabled = false;
            collectibleSpawner.StopAndClear();
            obstacleSpawner.StopAndClear();
        }
    }
}