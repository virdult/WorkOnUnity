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
        [SerializeField] private ItemSpawner bonusSpawner;
        [SerializeField] private ItemSpawner obstacleSpawner;
        [SerializeField] private CounterView scoreView;
        [SerializeField] private CounterView healthView;
        [SerializeField] private GameFlowView gameFlowView;

        private GameConfig _config;
        private ScoreModel _scoreModel;
        private HealthModel _healthModel;
        private GameState _state;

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

            gameFlowView.OnPlayClicked += StartRun;
            gameFlowView.OnRestartClicked += StartRun;
        }

        private void Start()
        {
            playerCollector.Configure(
                _config.player.smoothTime,
                _config.player.maxSpeed,
                _config.player.tiltFactor
            );

            scoreView.Configure(_config.ui.scoreFormat);
            healthView.Configure(_config.ui.healthFormat);
            gameFlowView.Configure(_config.ui.scoreFormat);

            playerCollector.enabled = false;
            _state = GameState.MainMenu;
            gameFlowView.ShowMainMenu();
        }

        private void OnDisable()
        {
            playerCollector.OnItemCollected -= HandleItemCollected;
            _scoreModel.OnScoreChanged -= scoreView.SetValue;

            playerCollector.OnObstacleHit -= HandleObstacleHit;
            _healthModel.OnHealthChanged -= healthView.SetValue;
            _healthModel.OnDied -= HandlePlayerDied;

            gameFlowView.OnPlayClicked -= StartRun;
            gameFlowView.OnRestartClicked -= StartRun;
        }

        private void StartRun()
        {
            if (_state == GameState.Playing) return;

            _state = GameState.Playing;
            gameFlowView.ShowPlaying();

            _scoreModel.Reset();
            _healthModel.Reset();

            playerCollector.ResetState();
            playerCollector.enabled = true;

            collectibleSpawner.Configure(
                _config.collectibleSpawner.spawnInterval,
                _config.collectibleSpawner.spawnY,
                _config.collectible.fallSpeed,
                _config.collectible.despawnY
            );

            bonusSpawner.Configure(
                _config.bonusSpawner.spawnInterval,
                _config.bonusSpawner.spawnY,
                _config.bonusCollectible.fallSpeed,
                _config.bonusCollectible.despawnY
            );

            obstacleSpawner.Configure(
                _config.obstacleSpawner.spawnInterval,
                _config.obstacleSpawner.spawnY,
                _config.obstacle.fallSpeed,
                _config.obstacle.despawnY
            );
        }

        private void HandleItemCollected(CollectibleType type)
        {
            if (_state != GameState.Playing) return;

            int points = type == CollectibleType.Bonus
                ? _config.bonusCollectible.pointValue
                : _config.collectible.pointValue;

            _scoreModel.AddScore(points);
        }

        private void HandleObstacleHit()
        {
            if (_state != GameState.Playing) return;
            _healthModel.TakeDamage(_config.obstacle.damage);
        }

        private void HandlePlayerDied()
        {
            if (_state != GameState.Playing) return;

            _state = GameState.GameOver;
            playerCollector.enabled = false;
            collectibleSpawner.StopAndClear();
            bonusSpawner.StopAndClear();
            obstacleSpawner.StopAndClear();
            gameFlowView.ShowGameOver(_scoreModel.CurrentScore);
        }
    }
}