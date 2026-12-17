using System.Collections;
using TMPro;
using UnityEngine;

namespace Project.UI
{
    public sealed class HealthView : MonoBehaviour
    {
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private float punchScale = 1.25f;
        [SerializeField] private float punchDuration = 0.15f;

        private Coroutine _punchRoutine;
        private bool _isInitialized;

        public void SetHealth(int health)
        {
            healthText.SetText("Health: {0}", health);

            if (!_isInitialized)
            {
                _isInitialized = true;
                return;
            }

            if (_punchRoutine != null)
            {
                StopCoroutine(_punchRoutine);
            }

            _punchRoutine = StartCoroutine(PunchRoutine());
        }

        private void OnDisable()
        {
            if (_punchRoutine != null)
            {
                StopCoroutine(_punchRoutine);
                _punchRoutine = null;
            }

            healthText.rectTransform.localScale = Vector3.one;
        }

        private IEnumerator PunchRoutine()
        {
            Transform target = healthText.rectTransform;
            Vector3 peakScale = Vector3.one * punchScale;
            float halfDuration = punchDuration * 0.5f;

            float elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                target.localScale = Vector3.Lerp(Vector3.one, peakScale, elapsed / halfDuration);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                target.localScale = Vector3.Lerp(peakScale, Vector3.one, elapsed / halfDuration);
                yield return null;
            }

            target.localScale = Vector3.one;
            _punchRoutine = null;
        }
    }
}