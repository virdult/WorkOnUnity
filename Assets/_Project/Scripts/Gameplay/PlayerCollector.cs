using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Gameplay
{
    public sealed class PlayerCollector : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 9f;
        [SerializeField] private float acceleration = 65f;
        [SerializeField] private float deceleration = 85f;
        [SerializeField] private float tiltFactor = 2f;

        private float _maxX;
        private float _currentVelocityX;

        public event Action<int> OnItemCollected;

        private void Awake()
        {
            float halfScreenWidth = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
            float halfPlayerWidth = GetComponent<SpriteRenderer>().bounds.extents.x;
            _maxX = halfScreenWidth - halfPlayerWidth;
        }

        private void Update()
        {
            float moveInput = 0f;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput += 1f;
            }

            float targetVelocityX = moveInput * moveSpeed;
            float rate = Mathf.Abs(targetVelocityX) > 0.01f ? acceleration : deceleration;
            _currentVelocityX = Mathf.MoveTowards(_currentVelocityX, targetVelocityX, rate * Time.deltaTime);

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + _currentVelocityX * Time.deltaTime, -_maxX, _maxX);
            transform.position = pos;

            transform.rotation = Quaternion.Euler(0f, 0f, -_currentVelocityX * tiltFactor);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Collectible item))
            {
                OnItemCollected?.Invoke(item.PointValue);
                item.ReturnToPool();
            }
        }
    }
}