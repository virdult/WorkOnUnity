using System;
using UnityEngine;

namespace Project.Gameplay
{
    public sealed class Collectible : MonoBehaviour
    {
        [SerializeField] private int pointValue = 10;
        [SerializeField] private float fallSpeed = 3f;
        [SerializeField] private float despawnY = -6f;

        private Action<Collectible> _releaseCallback;
        private bool _isReleased;

        public int PointValue => pointValue;

        public void Initialize(Action<Collectible> releaseCallback)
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