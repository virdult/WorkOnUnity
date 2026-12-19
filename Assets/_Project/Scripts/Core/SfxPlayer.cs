using UnityEngine;

namespace Project.Core
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SfxPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip deathClip;
        [SerializeField] private AudioClip leaveClip;
        [SerializeField] private AudioClip extractSuccessClip;
        [SerializeField] private AudioClip buttonClickClip;

        private AudioSource _audioSource;
        private float _volume = 1f;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        public void Configure(float volume)
        {
            _volume = Mathf.Clamp01(volume);
        }

        public void PlayPickup() => Play(pickupClip);
        public void PlayHit() => Play(hitClip);
        public void PlayDeath() => Play(deathClip);
        public void PlayLeave() => Play(leaveClip);
        public void PlayExtractSuccess() => Play(extractSuccessClip);
        public void PlayButtonClick() => Play(buttonClickClip);

        private void Play(AudioClip clip)
        {
            if (clip == null || _volume <= 0f) return;
            _audioSource.PlayOneShot(clip, _volume);
        }
    }
}