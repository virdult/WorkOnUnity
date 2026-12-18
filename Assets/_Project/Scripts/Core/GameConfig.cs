using System;

namespace Project.Core
{
    [Serializable]
    public sealed class GameConfig
    {
        public int startingHealth;
        public PlayerConfig player;
        public SpawnerConfig collectibleSpawner;
        public SpawnerConfig bonusSpawner;
        public SpawnerConfig obstacleSpawner;
        public CollectibleConfig collectible;
        public CollectibleConfig bonusCollectible;
        public ObstacleConfig obstacle;
        public UiConfig ui;
    }

    [Serializable]
    public struct PlayerConfig
    {
        public float smoothTime;
        public float maxSpeed;
        public float tiltFactor;
    }

    [Serializable]
    public struct SpawnerConfig
    {
        public float spawnInterval;
        public float spawnY;
    }

    [Serializable]
    public struct CollectibleConfig
    {
        public int pointValue;
        public float fallSpeed;
        public float despawnY;
    }

    [Serializable]
    public struct ObstacleConfig
    {
        public int damage;
        public float fallSpeed;
        public float despawnY;
    }

    [Serializable]
    public struct UiConfig
    {
        public string scoreFormat;
        public string healthFormat;
    }
}