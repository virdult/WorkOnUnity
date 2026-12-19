using System;

namespace Project.Core
{
    [Serializable]
    public sealed class GameConfig
    {
        public int startingHealth;
        public float resourceDespawnY;
        public PlayerConfig player;
        public PlayerVisualConfig playerVisual;
        public SpawnerConfig resourceSpawner;
        public SpawnerConfig obstacleSpawner;
        public SpeedRampConfig speedRamp;
        public ResourceDropConfig[] resources;
        public ObstacleConfig obstacle;
        public UiConfig ui;
        public JuiceConfig juice;
    }

    [Serializable]
    public struct PlayerConfig
    {
        public float smoothTime;
        public float maxSpeed;
    }

    [Serializable]
    public struct PlayerVisualConfig
    {
        public float animFps;
        public int[] cartThresholds;
    }

    [Serializable]
    public struct SpawnerConfig
    {
        public float spawnInterval;
        public float spawnY;
    }

    [Serializable]
    public struct SpeedRampConfig
    {
        public float secondsToMaxSpeed;
        public float maxSpeedMultiplier;
    }

    [Serializable]
    public struct ResourceDropConfig
    {
        public string id;
        public float chance;
        public int amount;
        public float fallSpeed;
        public float scale;
        public string colorHex;
    }

    [Serializable]
    public struct ObstacleConfig
    {
        public int damage;
        public float fallSpeed;
        public float scale;
        public float despawnY;
    }

    [Serializable]
    public struct UiConfig
    {
        public string woodFormat;
        public string stoneFormat;
        public string foodFormat;
        public string healthFormat;
        public string lostSummaryFormat;
        public string gameOverTitle;
        public string extractedTitle;
        public string bankedSummaryFormat;
        public string bankDisplayFormat;
        public string leaveButtonText;
        public string extractingButtonText;
    }

    [Serializable]
    public struct JuiceConfig
    {
        public float hitShakeDuration;
        public float hitShakeMagnitude;
        public int collectBurstCount;
        public int hitBurstCount;
        public string hitBurstColorHex;
        public float restartLockoutSeconds;
        public float sfxVolume;
    }
}