using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushMovOnEnable : MonoBehaviour
    {
        public float delayTimer = 0.0f;
        public float speedFactor = 1.0f;
        public Vector3 offsetOut;

        protected float _timer;
        protected bool _firstStart = true;
        protected Vector3 _orgPos;
        protected float _factor;
        protected float _factorVel;
        protected float _desiredFactor;
        private Vector3 _orgAdjust = Vector3.zero;

        // Update is called once per frame
        protected virtual void Update()
        {
            if (_timer >= 0.0f)
                _factor = Mathf.SmoothDamp(_factor, _desiredFactor, ref _factorVel, 0.20f * speedFactor);

            transform.localPosition = _orgPos + offsetOut * (1.0f - _factor) + _orgAdjust;
            _timer += Time.deltaTime;

            if (_desiredFactor <= 0.001f && _factor <= 0.01f)
            {
                gameObject.SetActive(false);
            }
        }

        public float GetFactor() { return _factor; }
        public void SetOut() { _desiredFactor = 0.0f; }
        public bool IsMovingOut() { return _desiredFactor <= 0.001f; }
        public bool IsDone() { return GetFactor() >= 0.975f && !IsMovingOut(); }

        public void SetIn()
        {
            if (gameObject.activeSelf)
                gameObject.SetActive(false);
            gameObject.SetActive(true);
        }

        public void SetOrgAdjust(Vector3 adjust) { _orgAdjust = adjust; }
        public void ResetOrgAdjust() { _orgAdjust = Vector3.zero; }

        void OnEnable()
        {
            if (_firstStart)
            {
                _orgPos = transform.localPosition;
                _firstStart = false;
            }

            _timer = -delayTimer;
            transform.localPosition = _orgPos + offsetOut;
            _factor = 0.0f;
            _desiredFactor = 1.0f;
            ResetOrgAdjust();
        }
    }
}