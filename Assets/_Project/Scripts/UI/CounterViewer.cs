using TMPro;
using UnityEngine;

namespace Project.UI
{
    [RequireComponent(typeof(ScalePunch))]
    public sealed class CounterView : MonoBehaviour
    {
        [SerializeField] private TMP_Text valueText;
        [SerializeField] private string format = "Score: {0}";

        private ScalePunch _scalePunch;
        private bool _isInitialized;

        private void Awake()
        {
            _scalePunch = GetComponent<ScalePunch>();
        }

        public void SetValue(int value)
        {
            valueText.SetText(format, value);

            if (!_isInitialized)
            {
                _isInitialized = true;
                return;
            }

            _scalePunch.Play();
        }
    }
}