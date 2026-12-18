using TMPro;
using UnityEngine;

namespace Project.UI
{
    [RequireComponent(typeof(ScalePunch))]
    public sealed class CounterView : MonoBehaviour
    {
        [SerializeField] private TMP_Text valueText;

        private ScalePunch _scalePunch;
        private string _format;
        private bool _isInitialized;

        private void Awake()
        {
            _scalePunch = GetComponent<ScalePunch>();
        }

        public void Configure(string format)
        {
            _format = format;
        }

        public void SetValue(int value)
        {
            valueText.SetText(_format, value);

            if (!_isInitialized)
            {
                _isInitialized = true;
                return;
            }

            _scalePunch.Play();
        }
    }
}