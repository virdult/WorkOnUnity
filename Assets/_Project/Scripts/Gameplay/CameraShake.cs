using UnityEngine;

namespace Project.Gameplay
{
    public sealed class CameraShake : MonoBehaviour
    {
        private Vector3 _baseLocalPosition;
        private float _duration;
        private float _remaining;
        private float _magnitude;

        private void Awake()
        {
            _baseLocalPosition = transform.localPosition;
        }

        public void Shake(float duration, float magnitude)
        {
            if (duration <= 0f || magnitude <= 0f) return;

            _duration = duration;
            _remaining = duration;
            _magnitude = magnitude;
        }

        private void LateUpdate()
        {
            if (_remaining <= 0f) return;

            _remaining -= Time.unscaledDeltaTime;
            if (_remaining <= 0f)
            {
                transform.localPosition = _baseLocalPosition;
                return;
            }

            float falloff = _remaining / _duration;
            Vector2 offset = Random.insideUnitCircle * (_magnitude * falloff);
            transform.localPosition = _baseLocalPosition + new Vector3(offset.x, offset.y, 0f);
        }

        private void OnDisable()
        {
            _remaining = 0f;
            transform.localPosition = _baseLocalPosition;
        }
    }
}