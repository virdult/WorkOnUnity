using System;
using UnityEngine;

namespace Project.Gameplay
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class FallingItem : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private Sprite _defaultSprite;
        private Action<FallingItem> _releaseCallback;
        private Func<float> _getSpeedMultiplier;
        private float _baseFallSpeed;
        private float _despawnY;
        private bool _isReleased;

        public SpriteRenderer SpriteRenderer => _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _defaultSprite = _spriteRenderer.sprite;
        }

        public void Initialize(
            Action<FallingItem> releaseCallback,
            float baseFallSpeed,
            float despawnY,
            Func<float> getSpeedMultiplier)
        {
            _releaseCallback = releaseCallback;
            _baseFallSpeed = baseFallSpeed;
            _despawnY = despawnY;
            _getSpeedMultiplier = getSpeedMultiplier;
            _isReleased = false;
        }

        public void SetBaseFallSpeed(float baseFallSpeed) => _baseFallSpeed = baseFallSpeed;

        public void SetScale(float scale) => transform.localScale = Vector3.one * scale;

        public void ApplyVisual(float scale, Color color, Sprite sprite = null)
        {
            transform.localScale = Vector3.one * scale;

            if (sprite != null)
            {
                _spriteRenderer.sprite = sprite;
                _spriteRenderer.color = Color.white;
            }
            else
            {
                _spriteRenderer.sprite = _defaultSprite;
                _spriteRenderer.color = color;
            }
        }

        private void Update()
        {
            float multiplier = _getSpeedMultiplier != null ? _getSpeedMultiplier() : 1f;
            transform.Translate(Vector3.down * (_baseFallSpeed * multiplier * Time.deltaTime));

            if (transform.position.y < _despawnY)
            {
                ReturnToPool();
            }
        }

        public void ReturnToPool()
        {
            if (_isReleased) return;
            _isReleased = true;
            _releaseCallback?.Invoke(this);
        }
    }
}