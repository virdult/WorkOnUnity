using Project.Gameplay;
using Project.UI;
using UnityEngine;

namespace Project.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private PlayerCollector playerCollector;
        [SerializeField] private CounterView scoreView;
        [SerializeField] private CounterView healthView;
        [SerializeField] private int startingHealth = 3;

        private ScoreModel _scoreModel;
        private HealthModel _healthModel;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _scoreModel = new ScoreModel();
            _healthModel = new HealthModel(startingHealth);
        }

        private void OnEnable()
        {
            playerCollector.OnItemCollected += _scoreModel.AddScore;
            _scoreModel.OnScoreChanged += scoreView.SetValue;

            playerCollector.OnObstacleHit += _healthModel.TakeDamage;
            _healthModel.OnHealthChanged += healthView.SetValue;
            _healthModel.OnDied += HandlePlayerDied;
        }

        private void Start()
        {
            scoreView.SetValue(_scoreModel.CurrentScore);
            healthView.SetValue(_healthModel.CurrentHealth);
        }

        private void OnDisable()
        {
            playerCollector.OnItemCollected -= _scoreModel.AddScore;
            _scoreModel.OnScoreChanged -= scoreView.SetValue;

            playerCollector.OnObstacleHit -= _healthModel.TakeDamage;
            _healthModel.OnHealthChanged -= healthView.SetValue;
            _healthModel.OnDied -= HandlePlayerDied;
        }

        private void HandlePlayerDied()
        {
            playerCollector.enabled = false;
        }
    }
}