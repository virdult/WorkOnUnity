using System;
using UnityEngine;

namespace Project.Gameplay
{
    public sealed class Obstacle : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private float fallSpeed = 3f;
        [SerializeField] private float despawnY = -6f;

        private Action<Obstacle> _releaseCallback;
        private bool _isReleased;

        public int Damage => damage;

        public void Initialize(Action<Obstacle> releaseCallback)
        {
            _releaseCallback = releaseCallback;
            _isReleased = false;
        }

        private void Update()
        {
            transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime));

            if (transform.position.y < despawnY)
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