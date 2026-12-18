using System;
using UnityEngine;

namespace Project.Gameplay
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CartCharacterView : MonoBehaviour
    {
        [Serializable]
        public struct CartTierFrames
        {
            public Sprite[] frames;
        }

        [SerializeField] private CartTierFrames[] tiers = Array.Empty<CartTierFrames>();

        private SpriteRenderer _spriteRenderer;
        private float _animFps = 8f;
        private int[] _thresholds = Array.Empty<int>();
        private int _currentTier;
        private int _frameIndex;
        private float _frameTimer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Configure(float animFps, int[] cartThresholds)
        {
            _animFps = animFps;
            _thresholds = cartThresholds ?? Array.Empty<int>();
            SetCollectedCount(0);
        }

        public void SetCollectedCount(int totalCollected)
        {
            if (tiers == null || tiers.Length == 0) return;

            int nextTier = 0;
            for (int i = 0; i < _thresholds.Length; i++)
            {
                if (totalCollected >= _thresholds[i])
                {
                    nextTier = i + 1;
                }
            }

            nextTier = Mathf.Clamp(nextTier, 0, tiers.Length - 1);
            if (nextTier == _currentTier && _spriteRenderer.sprite != null)
            {
                return;
            }

            _currentTier = nextTier;
            ApplyCurrentFrame();
        }

        private void Update()
        {
            if (_animFps <= 0f || tiers == null || tiers.Length == 0) return;

            Sprite[] frames = tiers[_currentTier].frames;
            if (frames == null || frames.Length <= 1) return;

            float frameDuration = 1f / _animFps;
            _frameTimer += Time.deltaTime;

            if (_frameTimer >= frameDuration)
            {
                _frameTimer -= frameDuration;
                _frameIndex = (_frameIndex + 1) % frames.Length;
                ApplyCurrentFrame();
            }
        }

        private void ApplyCurrentFrame()
        {
            Sprite[] frames = tiers[_currentTier].frames;
            if (frames == null || frames.Length == 0) return;

            _frameIndex %= frames.Length;
            Sprite sprite = frames[_frameIndex];
            if (sprite != null)
            {
                _spriteRenderer.sprite = sprite;
            }
        }
    }
}