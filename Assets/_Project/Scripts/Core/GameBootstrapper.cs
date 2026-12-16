using Project.Gameplay;
using Project.UI;
using UnityEngine;

namespace Project.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private PlayerCollector playerCollector;
        [SerializeField] private ScoreView scoreView;

        private ScoreModel _scoreModel;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _scoreModel = new ScoreModel();
        }

        private void OnEnable()
        {
            playerCollector.OnItemCollected += _scoreModel.AddScore;
            _scoreModel.OnScoreChanged += scoreView.SetScore;
        }

        private void Start()
        {
            scoreView.SetScore(_scoreModel.CurrentScore);
        }

        private void OnDisable()
        {
            playerCollector.OnItemCollected -= _scoreModel.AddScore;
            _scoreModel.OnScoreChanged -= scoreView.SetScore;
        }
    }
}