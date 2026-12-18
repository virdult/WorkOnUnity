using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public sealed class GameFlowView : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button playButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private TMP_Text finalScoreText;

        private string _finalScoreFormat;

        public event Action OnPlayClicked;
        public event Action OnRestartClicked;

        public void Configure(string finalScoreFormat)
        {
            _finalScoreFormat = finalScoreFormat;
        }

        private void OnEnable()
        {
            playButton.onClick.AddListener(HandlePlayClicked);
            restartButton.onClick.AddListener(HandleRestartClicked);
        }

        private void OnDisable()
        {
            playButton.onClick.RemoveListener(HandlePlayClicked);
            restartButton.onClick.RemoveListener(HandleRestartClicked);
        }

        public void ShowMainMenu()
        {
            mainMenuPanel.SetActive(true);
            hudPanel.SetActive(false);
            gameOverPanel.SetActive(false);
        }

        public void ShowPlaying()
        {
            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(true);
            gameOverPanel.SetActive(false);
        }

        public void ShowGameOver(int finalScore)
        {
            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(false);
            gameOverPanel.SetActive(true);
            finalScoreText.SetText(_finalScoreFormat, finalScore);
        }

        private void HandlePlayClicked() => OnPlayClicked?.Invoke();
        private void HandleRestartClicked() => OnRestartClicked?.Invoke();
    }
}