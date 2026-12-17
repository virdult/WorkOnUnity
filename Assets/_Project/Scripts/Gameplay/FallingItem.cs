using System;
using UnityEngine;

namespace Project.Gameplay
{
    public sealed class FallingItem : MonoBehaviour
    {
        private Action<FallingItem> _releaseCallback;
        private float _fallSpeed;
        private float _despawnY;
        private bool _isReleased;

        public void Initialize(Action<FallingItem> releaseCallback, float fallSpeed, float despawnY)
        {
            _releaseCallback = releaseCallback;
            _fallSpeed = fallSpeed;
            _despawnY = despawnY;
            _isReleased = false;
        }

        private void Update()
        {
            transform.Translate(Vector3.down * (_fallSpeed * Time.deltaTime));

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