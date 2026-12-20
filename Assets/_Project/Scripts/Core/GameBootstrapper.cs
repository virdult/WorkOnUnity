using System;
using System.Collections.Generic;
using Project.Gameplay;
using Project.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        private struct ResolvedDrop
        {
            public ResourceType Type;
            public float Chance;
            public int Amount;
            public float FallSpeed;
            public float Scale;
            public Color Color;
        }

        [SerializeField] private TextAsset configJson;
        [SerializeField] private PlayerCollector playerCollector;
        [SerializeField] private CartCharacterView cartCharacterView;
        [SerializeField] private ResourceVisualSet resourceVisualSet;
        [SerializeField] private ItemSpawner resourceSpawner;
        [SerializeField] private ItemSpawner obstacleSpawner;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private ParticleBurstPool burstPool;
        [SerializeField] private SfxPlayer sfxPlayer;
        [SerializeField] private CounterView woodView;
        [SerializeField] private CounterView stoneView;
        [SerializeField] private CounterView foodView;
        [SerializeField] private CounterView healthView;
        [SerializeField] private GameFlowView gameFlowView;

        private GameConfig _config;
        private RunInventoryModel _runInventory;
        private ResourceBankModel _bankModel;
        private BankSaveStore _bankStore;
        private HealthModel _healthModel;
        private ResolvedDrop[] _resourceDrops;
        private float _totalResourceWeight;
        private int _lastActiveDropIndex = -1;
        private float _currentSpeedMultiplier = 1f;
        private float _elapsedRunTime;
        private Color _hitBurstColor = Color.red;
        private GameState _state;

        private Func<float> _getSpeedMultiplier;
        private Action<FallingItem> _configureResourceItem;
        private Action<FallingItem> _configureObstacleItem;

        private bool IsRunActive => _state == GameState.Playing || _state == GameState.Extracting;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _config = JsonUtility.FromJson<GameConfig>(configJson.text);
            if (!ColorUtility.TryParseHtmlString(_config.juice.hitBurstColorHex, out _hitBurstColor))
            {
                _hitBurstColor = Color.red;
            }

            _runInventory = new RunInventoryModel();
            _bankStore = new BankSaveStore();
            _bankModel = new ResourceBankModel();
            _bankModel.LoadFromSaveData(_bankStore.Load());
            _healthModel = new HealthModel(_config.startingHealth);

            _getSpeedMultiplier = GetSpeedMultiplier;
            _configureResourceItem = ConfigureResourceItem;
            _configureObstacleItem = ConfigureObstacleItem;

            BuildDropTable();
        }

        private void OnEnable()
        {
            playerCollector.OnItemCollected += HandleItemCollected;
            _runInventory.OnResourceChanged += HandleResourceChanged;
            _runInventory.OnTotalChanged += HandleTotalChanged;

            playerCollector.OnObstacleHit += HandleObstacleHit;
            _healthModel.OnHealthChanged += healthView.SetValue;
            _healthModel.OnDied += HandlePlayerDied;

            gameFlowView.OnPlayClicked += StartRun;
            gameFlowView.OnLeaveClicked += HandleLeaveClicked;
            gameFlowView.OnRestartClicked += StartRun;
            gameFlowView.OnVillageClicked += HandleVillageClicked;
        }

        private void Start()
        {
            playerCollector.Configure(
                _config.player.smoothTime,
                _config.player.maxSpeed
            );

            cartCharacterView.Configure(
                _config.playerVisual.animFps,
                _config.playerVisual.cartThresholds
            );

            if (sfxPlayer != null) sfxPlayer.Configure(_config.juice.sfxVolume);

            woodView.Configure(_config.ui.woodFormat);
            stoneView.Configure(_config.ui.stoneFormat);
            foodView.Configure(_config.ui.foodFormat);
            healthView.Configure(_config.ui.healthFormat);

            gameFlowView.Configure(new GameFlowLabels
            {
                LostSummaryFormat = _config.ui.lostSummaryFormat,
                GameOverTitle = _config.ui.gameOverTitle,
                ExtractedTitle = _config.ui.extractedTitle,
                BankedSummaryFormat = _config.ui.bankedSummaryFormat,
                BankDisplayFormat = _config.ui.bankDisplayFormat,
                LeaveButtonText = _config.ui.leaveButtonText,
                ExtractingButtonText = _config.ui.extractingButtonText,
                RestartLockoutSeconds = _config.juice.restartLockoutSeconds
            });

            Debug.Log($"Bank save path: {_bankStore.SavePath}");
            RefreshBankDisplay();

            playerCollector.enabled = false;
            _state = GameState.MainMenu;
            gameFlowView.ShowMainMenu();
        }

        private void OnDisable()
        {
            playerCollector.OnItemCollected -= HandleItemCollected;
            _runInventory.OnResourceChanged -= HandleResourceChanged;
            _runInventory.OnTotalChanged -= HandleTotalChanged;

            playerCollector.OnObstacleHit -= HandleObstacleHit;
            _healthModel.OnHealthChanged -= healthView.SetValue;
            _healthModel.OnDied -= HandlePlayerDied;

            gameFlowView.OnPlayClicked -= StartRun;
            gameFlowView.OnLeaveClicked -= HandleLeaveClicked;
            gameFlowView.OnRestartClicked -= StartRun;
            gameFlowView.OnVillageClicked -= HandleVillageClicked;
        }

        private void Update()
        {
            if (_state == GameState.Playing)
            {
                _elapsedRunTime += Time.deltaTime;
                float t = _config.speedRamp.secondsToMaxSpeed > 0f
                    ? _elapsedRunTime / _config.speedRamp.secondsToMaxSpeed
                    : 1f;
                _currentSpeedMultiplier = Mathf.Lerp(1f, _config.speedRamp.maxSpeedMultiplier, t);
            }
            else if (_state == GameState.Extracting)
            {
                CheckExtractionComplete();
            }
        }

        private void BuildDropTable()
        {
            var resolved = new List<ResolvedDrop>();
            _totalResourceWeight = 0f;
            _lastActiveDropIndex = -1;

            if (_config.resources == null)
            {
                _resourceDrops = Array.Empty<ResolvedDrop>();
                Debug.LogError("GameConfig.json is missing the 'resources' array.");
                return;
            }

            for (int i = 0; i < _config.resources.Length; i++)
            {
                ResourceDropConfig entry = _config.resources[i];
                if (!Enum.TryParse(entry.id, true, out ResourceType type))
                {
                    Debug.LogError($"Unknown resource id '{entry.id}' in GameConfig.json.");
                    continue;
                }

                if (!ColorUtility.TryParseHtmlString(entry.colorHex, out Color color))
                {
                    color = Color.white;
                }

                float chance = Mathf.Max(0f, entry.chance);
                resolved.Add(new ResolvedDrop
                {
                    Type = type,
                    Chance = chance,
                    Amount = entry.amount,
                    FallSpeed = entry.fallSpeed,
                    Scale = entry.scale,
                    Color = color
                });

                if (chance > 0f)
                {
                    _totalResourceWeight += chance;
                    _lastActiveDropIndex = resolved.Count - 1;
                }
            }

            _resourceDrops = resolved.ToArray();
        }

        private void StartRun()
        {
            if (IsRunActive) return;
            if (_lastActiveDropIndex < 0)
            {
                Debug.LogError("No resource entries have chance > 0 in GameConfig.json.");
                return;
            }

            if (sfxPlayer != null) sfxPlayer.PlayButtonClick();

            _state = GameState.Playing;
            _currentSpeedMultiplier = 1f;
            _elapsedRunTime = 0f;
            gameFlowView.ShowPlaying();

            _runInventory.Reset();
            _healthModel.Reset();

            playerCollector.ResetState();
            playerCollector.enabled = true;

            resourceSpawner.Configure(
                _config.resourceSpawner.spawnInterval,
                _config.resourceSpawner.spawnY,
                _resourceDrops[_lastActiveDropIndex].FallSpeed,
                _config.resourceDespawnY,
                _getSpeedMultiplier,
                _configureResourceItem
            );

            obstacleSpawner.Configure(
                _config.obstacleSpawner.spawnInterval,
                _config.obstacleSpawner.spawnY,
                _config.obstacle.fallSpeed,
                _config.obstacle.despawnY,
                _getSpeedMultiplier,
                _configureObstacleItem
            );
        }

        private void HandleLeaveClicked()
        {
            if (_state != GameState.Playing) return;

            _state = GameState.Extracting;
            if (sfxPlayer != null) sfxPlayer.PlayLeave();
            resourceSpawner.StopSpawning();
            obstacleSpawner.StopSpawning();
            gameFlowView.ShowExtracting();

            CheckExtractionComplete();
        }

        private void HandleVillageClicked()
        {
            if (IsRunActive) return;
            if (string.IsNullOrEmpty(_config.scenes.villageSceneName))
            {
                Debug.LogError("scenes.villageSceneName is empty in GameConfig.json.");
                return;
            }

            SceneManager.LoadScene(_config.scenes.villageSceneName);
        }

        private void CheckExtractionComplete()
        {
            if (resourceSpawner.ActiveCount > 0 || obstacleSpawner.ActiveCount > 0) return;

            _state = GameState.GameOver;
            playerCollector.enabled = false;
            resourceSpawner.StopAndClear();
            obstacleSpawner.StopAndClear();

            int runWood = _runInventory.GetAmount(ResourceType.Wood);
            int runStone = _runInventory.GetAmount(ResourceType.Stone);
            int runFood = _runInventory.GetAmount(ResourceType.Food);
            int runIron = _runInventory.GetAmount(ResourceType.Iron);

            if (_bankModel.DepositFrom(_runInventory))
            {
                _bankStore.Save(_bankModel.ToSaveData());
            }

            RefreshBankDisplay();
            if (sfxPlayer != null) sfxPlayer.PlayExtractSuccess();
            gameFlowView.ShowExtracted(
                runWood, runStone, runFood, runIron,
                _bankModel.GetAmount(ResourceType.Wood),
                _bankModel.GetAmount(ResourceType.Stone),
                _bankModel.GetAmount(ResourceType.Food),
                _bankModel.GetAmount(ResourceType.Iron)
            );
        }

        private void RefreshBankDisplay()
        {
            gameFlowView.UpdateBankText(
                _bankModel.GetAmount(ResourceType.Wood),
                _bankModel.GetAmount(ResourceType.Stone),
                _bankModel.GetAmount(ResourceType.Food),
                _bankModel.GetAmount(ResourceType.Iron)
            );
        }

        private float GetSpeedMultiplier() => _currentSpeedMultiplier;

        private void ConfigureResourceItem(FallingItem item)
        {
            ResolvedDrop drop = PickRandomResource();
            if (item.TryGetComponent(out Collectible collectible))
            {
                collectible.Configure(drop.Type, drop.Amount);
            }

            item.SetBaseFallSpeed(drop.FallSpeed);
            Sprite dropSprite = resourceVisualSet != null ? resourceVisualSet.GetDropSprite(drop.Type) : null;
            item.ApplyVisual(drop.Scale, drop.Color, dropSprite);
        }

        private void ConfigureObstacleItem(FallingItem item)
        {
            item.SetScale(_config.obstacle.scale);
        }

        private ResolvedDrop PickRandomResource()
        {
            float roll = UnityEngine.Random.value * _totalResourceWeight;
            float cumulative = 0f;

            for (int i = 0; i < _resourceDrops.Length; i++)
            {
                if (_resourceDrops[i].Chance <= 0f) continue;

                cumulative += _resourceDrops[i].Chance;
                if (roll <= cumulative)
                {
                    return _resourceDrops[i];
                }
            }

            return _resourceDrops[_lastActiveDropIndex];
        }

        private void HandleItemCollected(ResourceType type, int amount, Vector3 worldPos)
        {
            if (!IsRunActive) return;

            _runInventory.Add(type, amount);
            if (burstPool != null) burstPool.Play(worldPos, GetResourceColor(type), _config.juice.collectBurstCount);
            if (sfxPlayer != null) sfxPlayer.PlayPickup();
        }

        private Color GetResourceColor(ResourceType type)
        {
            for (int i = 0; i < _resourceDrops.Length; i++)
            {
                if (_resourceDrops[i].Type == type)
                {
                    return _resourceDrops[i].Color;
                }
            }

            return Color.white;
        }

        private void HandleResourceChanged(ResourceType type, int value)
        {
            switch (type)
            {
                case ResourceType.Wood:
                    woodView.SetValue(value);
                    break;
                case ResourceType.Stone:
                    stoneView.SetValue(value);
                    break;
                case ResourceType.Food:
                    foodView.SetValue(value);
                    break;
            }
        }

        private void HandleTotalChanged(int total)
        {
            if (!IsRunActive) return;
            cartCharacterView.SetCollectedCount(total);
        }

        private void HandleObstacleHit(Vector3 worldPos)
        {
            if (!IsRunActive) return;

            if (burstPool != null) burstPool.Play(worldPos, _hitBurstColor, _config.juice.hitBurstCount);
            if (cameraShake != null) cameraShake.Shake(_config.juice.hitShakeDuration, _config.juice.hitShakeMagnitude);
            if (sfxPlayer != null) sfxPlayer.PlayHit();
            _healthModel.TakeDamage(_config.obstacle.damage);
        }

        private void HandlePlayerDied()
        {
            if (!IsRunActive) return;

            _state = GameState.GameOver;
            if (sfxPlayer != null) sfxPlayer.PlayDeath();
            playerCollector.enabled = false;
            resourceSpawner.StopAndClear();
            obstacleSpawner.StopAndClear();
            RefreshBankDisplay();
            gameFlowView.ShowGameOver(_runInventory.TotalCollected);
        }
    }
}