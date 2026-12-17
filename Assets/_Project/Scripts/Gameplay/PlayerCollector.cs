using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Gameplay
{
    public sealed class PlayerCollector : MonoBehaviour
    {
        [SerializeField] private float smoothTime = 0.05f;
        [SerializeField] private float maxSpeed = 25f;
        [SerializeField] private float tiltFactor = 1.5f;

        private Camera _mainCamera;
        private float _maxX;
        private float _currentVelocityX;
        private float _dragOffsetX;
        private bool _isDragging;

        public event Action<int> OnItemCollected;
        public event Action<int> OnObstacleHit;

        private void Awake()
        {
            _mainCamera = Camera.main;
            float halfScreenWidth = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            float halfPlayerWidth = GetComponent<SpriteRenderer>().bounds.extents.x;
            _maxX = halfScreenWidth - halfPlayerWidth;
        }

        private void Update()
        {
            float targetX = transform.position.x;

            Pointer pointer = Pointer.current;
            if (pointer != null)
            {
                if (pointer.press.wasPressedThisFrame)
                {
                    float pointerWorldX = ScreenToWorldX(pointer.position.ReadValue());
                    _dragOffsetX = transform.position.x - pointerWorldX;
                    _isDragging = true;
                }
                else if (pointer.press.isPressed && _isDragging)
                {
                    float pointerWorldX = ScreenToWorldX(pointer.position.ReadValue());
                    targetX = Mathf.Clamp(pointerWorldX + _dragOffsetX, -_maxX, _maxX);
                    _dragOffsetX = targetX - pointerWorldX;
                }
                else if (pointer.press.wasReleasedThisFrame)
                {
                    _isDragging = false;
                }
            }

            float nextX = Mathf.SmoothDamp(transform.position.x, targetX, ref _currentVelocityX, smoothTime, maxSpeed);
            nextX = Mathf.Clamp(nextX, -_maxX, _maxX);

            Vector3 pos = transform.position;
            pos.x = nextX;
            transform.position = pos;

            transform.rotation = Quaternion.Euler(0f, 0f, -_currentVelocityX * tiltFactor);
        }

        private float ScreenToWorldX(Vector2 screenPosition)
        {
            float zDepth = -_mainCamera.transform.position.z;
            return _mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, zDepth)).x;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!enabled) return;
            if (!other.TryGetComponent(out FallingItem falling)) return;

            if (other.TryGetComponent(out Collectible collectible))
            {
                int value = collectible.PointValue;
                falling.ReturnToPool();
                OnItemCollected?.Invoke(value);
            }
            else if (other.TryGetComponent(out Obstacle obstacle))
            {
                int damage = obstacle.Damage;
                falling.ReturnToPool();
                OnObstacleHit?.Invoke(damage);
            }
        }
    }
}