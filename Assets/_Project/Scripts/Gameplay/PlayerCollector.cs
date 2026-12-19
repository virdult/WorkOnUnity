using System;
using Project.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

namespace Project.Gameplay
{
    public sealed class PlayerCollector : MonoBehaviour
    {
        private Camera _mainCamera;
        private Vector3 _startPosition;
        private float _smoothTime;
        private float _maxSpeed;
        private float _maxX;
        private float _currentVelocityX;
        private float _dragOffsetX;
        private bool _isDragging;

        public event Action<ResourceType, int, Vector3> OnItemCollected;
        public event Action<Vector3> OnObstacleHit;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _startPosition = transform.position;
            float halfScreenWidth = _mainCamera.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            float halfPlayerWidth = GetComponent<SpriteRenderer>().bounds.extents.x;
            _maxX = halfScreenWidth - halfPlayerWidth;
        }

        public void Configure(float smoothTime, float maxSpeed)
        {
            _smoothTime = smoothTime;
            _maxSpeed = maxSpeed;
        }

        public void ResetState()
        {
            _currentVelocityX = 0f;
            _dragOffsetX = 0f;
            _isDragging = false;
            transform.SetPositionAndRotation(_startPosition, Quaternion.identity);
        }

        private void Update()
        {
            float targetX = transform.position.x;

            Pointer pointer = Pointer.current;
            if (pointer != null)
            {
                if (pointer.press.wasPressedThisFrame && !IsPointerOverUi(pointer))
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

            float nextX = Mathf.SmoothDamp(transform.position.x, targetX, ref _currentVelocityX, _smoothTime, _maxSpeed);
            nextX = Mathf.Clamp(nextX, -_maxX, _maxX);

            Vector3 pos = transform.position;
            pos.x = nextX;
            transform.position = pos;
        }

        private float ScreenToWorldX(Vector2 screenPosition)
        {
            float zDepth = -_mainCamera.transform.position.z;
            return _mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, zDepth)).x;
        }

        private static bool IsPointerOverUi(Pointer pointer)
        {
            if (EventSystem.current == null) return false;

            if (pointer is Touchscreen touchscreen)
            {
                return EventSystem.current.IsPointerOverGameObject(touchscreen.primaryTouch.touchId.ReadValue());
            }

            return EventSystem.current.IsPointerOverGameObject();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!enabled) return;
            if (!other.TryGetComponent(out FallingItem falling)) return;

            Vector3 impactPos = other.transform.position;

            if (other.TryGetComponent(out Collectible collectible))
            {
                ResourceType type = collectible.Type;
                int amount = collectible.Amount;
                falling.ReturnToPool();
                OnItemCollected?.Invoke(type, amount, impactPos);
            }
            else if (other.TryGetComponent(out Obstacle _))
            {
                falling.ReturnToPool();
                OnObstacleHit?.Invoke(impactPos);
            }
        }
    }
}