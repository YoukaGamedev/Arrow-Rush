using UnityEngine;
using System.Collections;

namespace Logcat.ArrowRush
{
    public class ArrowRushCombineEffect : MonoBehaviour
    {
        private ParticleSystem[] _particles;
        private bool _isPlaying = false;
        private Transform _followObj;
        private Vector3 _offsetPos;

        private void Awake()
        {
            _particles = this.gameObject.GetComponentsInChildren<ParticleSystem>();
        }

        // Update is called once per frame
        void Update()
        {
            if (!IsAnyParticlePlaying())
                ResetMe();
            if (_followObj != null)
                transform.position = _followObj.position + _offsetPos;
        }

        public void Play(Vector3 pos, Transform followObj = null)
        {
            if (_isPlaying)
                return;

            _followObj = followObj;
            _offsetPos = pos;
            if (_followObj)
                pos = _followObj.position + _offsetPos;
            this.transform.position = pos;
            this.gameObject.SetActive(true);

            _isPlaying = true;
            for (int w = 0; w < _particles.Length; w++)
            {
                _particles[w].Play();
            }
            this.transform.position = pos;
        }

        public void Play()
        {
            if (_isPlaying)
                return;
            _followObj = null;
            _offsetPos = Vector3.zero;
            this.gameObject.SetActive(true);
            _isPlaying = true;
            for (int w = 0; w < _particles.Length; w++)
            {
                _particles[w].Play();
            }
        }

        public void StopNPlay()
        {
            Stop(true);
            Play();
        }

        public void StopNPlay(Vector3 pos)
        {
            Stop(true);
            Play(pos);
        }

        public void Stop(bool reset = false)
        {
            if (!_isPlaying && !reset)
                return;
            _isPlaying = false;
            for (int w = 0; w < _particles.Length; w++)
                _particles[w].Stop();
        }

        public bool IsPlaying()
        {
            return _isPlaying;
        }

        public bool IsAnyParticlePlaying()
        {
            if (_particles == null)
                return false;
            for (int w = 0; w < _particles.Length; w++)
                if (_particles[w].isPlaying)
                    return true;
            return false;
        }

        public void ResetMe()
        {
            _followObj = null;
            _isPlaying = false;
            for (int w = 0; w < _particles.Length; w++)
                _particles[w].Clear(true);
            this.gameObject.SetActive(false);
        }
    }
}