using System;
using UnityEngine;

namespace Project.Gameplay
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class ParticleBurst : MonoBehaviour
    {
        private ParticleSystem _ps;
        private Action<ParticleBurst> _releaseCallback;
        private bool _isReleased;

        private void Awake()
        {
            _ps = GetComponent<ParticleSystem>();

            var main = _ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.stopAction = ParticleSystemStopAction.Callback;

            var emission = _ps.emission;
            emission.enabled = false;
        }

        public void Play(Vector3 position, Color color, int count, Action<ParticleBurst> releaseCallback)
        {
            _releaseCallback = releaseCallback;
            _isReleased = false;

            transform.position = position;

            var main = _ps.main;
            main.startColor = color;

            _ps.Clear();
            _ps.Play();
            _ps.Emit(count);
        }

        private void OnParticleSystemStopped()
        {
            if (_isReleased) return;
            _isReleased = true;
            _releaseCallback?.Invoke(this);
        }
    }
}