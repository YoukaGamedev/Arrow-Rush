using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushScaleOnEnable : MonoBehaviour
    {
        public float scaleAmp = 0.4f;
        public float delayTimer = 0.0f;
        private float _timer;
        private Vector3 _orgScale;
        [HideInInspector] [System.NonSerialized] public float factor = 1.0f;

        void Awake()
        {
            if (_orgScale.magnitude <= Mathf.Epsilon)
                _orgScale = transform.localScale;
        }

        // Update is called once per frame
        void Update()
        {
            float f = ArrowRushHelper.ScaleEffect(_timer, scaleAmp) * factor;
            Vector3 s = _orgScale * f;
            transform.localScale = s;
            _timer += Time.deltaTime;
        }

        void OnEnable()
        {
            if (delayTimer >= 0.0f)
                _timer = -delayTimer;
            else
                _timer = 0.0f;
            transform.localScale = Vector3.zero;
        }

        public float GetTimer() { return _timer; }
        public bool IsFnished() { return _timer >= 1.0f; }
        public void SetTimer(float timer) { _timer = timer; }
        public void SetOrgScale(Vector3 s) { _orgScale = s; }

        public void Activate()
        {
            gameObject.SetActive(false);
            gameObject.SetActive(true);
        }
    }
}