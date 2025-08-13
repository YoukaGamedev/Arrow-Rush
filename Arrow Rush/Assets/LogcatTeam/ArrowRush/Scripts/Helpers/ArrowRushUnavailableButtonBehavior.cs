using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushUnavailableButtonBehavior : MonoBehaviour
    {
        private float _timer = 10.0f;

        private void Update()
        {
            float factor = _timer;
            if (factor > 1.0f)
                factor = 1.0f;
            Vector3 r = transform.localEulerAngles;
            r.z = (1.0f - factor) * 17.5f * Mathf.Sin(factor * Mathf.PI * 9.0f);
            transform.localEulerAngles = r;
            _timer += Time.deltaTime;

            if (factor >= 1.0f)
            {
                enabled = false;
                transform.localEulerAngles = Vector3.zero;
            }
        }

        public void StartBehaviour()
        {
            if (!gameObject.activeSelf)
                return;

            enabled = true;
            _timer = 0.0f;
        }
    }
}