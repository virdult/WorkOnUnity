using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public struct GameFlowLabels
    {
        public string LostSummaryFormat;
        public string GameOverTitle;
        public string ExtractedTitle;
        public string BankedSummaryFormat;
        public string BankDisplayFormat;
        public string LeaveButtonText;
        public string ExtractingButtonText;
        public float RestartLockoutSeconds;
    }

    public sealed class GameFlowView : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button playButton;
        [SerializeField] private Button leaveButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button villageButton;
        [SerializeField] private TMP_Text leaveButtonText;
        [SerializeField] private TMP_Text bankText;
        [SerializeField] private TMP_Text gameOverTitleText;
        [SerializeField] private TMP_Text finalScoreText;

        private GameFlowLabels _labels;
        private float _restartLockoutTimer;

        public event Action OnPlayClicked;
        public event Action OnLeaveClicked;
        public event Action OnRestartClicked;
        public event Action OnVillageClicked;

        public void Configure(GameFlowLabels labels)
        {
            _labels = labels;
        }

        private void OnEnable()
        {
            playButton.onClick.AddListener(HandlePlayClicked);
            leaveButton.onClick.AddListener(HandleLeaveClicked);
            restartButton.onClick.AddListener(HandleRestartClicked);
            if (villageButton != null) villageButton.onClick.AddListener(HandleVillageClicked);
        }

        private void OnDisable()
        {
            playButton.onClick.RemoveListener(HandlePlayClicked);
            leaveButton.onClick.RemoveListener(HandleLeaveClicked);
            restartButton.onClick.RemoveListener(HandleRestartClicked);
            if (villageButton != null) villageButton.onClick.RemoveListener(HandleVillageClicked);
        }

        private void Update()
        {
            if (_restartLockoutTimer <= 0f) return;

            _restartLockoutTimer -= Time.unscaledDeltaTime;
            if (_restartLockoutTimer <= 0f)
            {
                restartButton.interactable = true;
            }
        }

        public void ShowMainMenu()
        {
            _restartLockoutTimer = 0f;
            restartButton.interactable = true;

            mainMenuPanel.SetActive(true);
            hudPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            if (villageButton != null) villageButton.gameObject.SetActive(true);
        }

        public void ShowPlaying()
        {
            _restartLockoutTimer = 0f;
            restartButton.interactable = true;

            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(true);
            gameOverPanel.SetActive(false);
            if (villageButton != null) villageButton.gameObject.SetActive(false);

            leaveButton.interactable = true;
            leaveButtonText.text = _labels.LeaveButtonText;
        }

        public void ShowExtracting()
        {
            leaveButton.interactable = false;
            leaveButtonText.text = _labels.ExtractingButtonText;
        }

        public void UpdateBankText(int wood, int stone, int food, int iron)
        {
            bankText.text = string.Format(_labels.BankDisplayFormat, wood, stone, food, iron);
        }

        public void ShowGameOver(int lostItemCount)
        {
            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(false);
            gameOverPanel.SetActive(true);
            if (villageButton != null) villageButton.gameObject.SetActive(true);

            gameOverTitleText.text = _labels.GameOverTitle;
            finalScoreText.text = string.Format(_labels.LostSummaryFormat, lostItemCount);
            BeginRestartLockout();
        }

        public void ShowExtracted(
            int runWood, int runStone, int runFood, int runIron,
            int bankWood, int bankStone, int bankFood, int bankIron)
        {
            mainMenuPanel.SetActive(false);
            hudPanel.SetActive(false);
            gameOverPanel.SetActive(true);
            if (villageButton != null) villageButton.gameObject.SetActive(true);

            gameOverTitleText.text = _labels.ExtractedTitle;
            string bankedLine = string.Format(_labels.BankedSummaryFormat, runWood, runStone, runFood, runIron);
            string totalLine = string.Format(_labels.BankDisplayFormat, bankWood, bankStone, bankFood, bankIron);
            finalScoreText.text = $"{bankedLine}\n{totalLine}";
            BeginRestartLockout();
        }

        private void BeginRestartLockout()
        {
            _restartLockoutTimer = _labels.RestartLockoutSeconds;
            restartButton.interactable = _restartLockoutTimer <= 0f;
        }

        private void HandlePlayClicked() => OnPlayClicked?.Invoke();
        private void HandleLeaveClicked() => OnLeaveClicked?.Invoke();
        private void HandleVillageClicked() => OnVillageClicked?.Invoke();

        private void HandleRestartClicked()
        {
            if (_restartLockoutTimer > 0f) return;
            OnRestartClicked?.Invoke();
        }
    }
}