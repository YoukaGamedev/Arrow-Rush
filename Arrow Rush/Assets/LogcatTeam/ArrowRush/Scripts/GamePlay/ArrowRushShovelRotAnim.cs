using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushShovelRotAnim : MonoBehaviour
    {
        private float _timeOffset = 0.0f;
        private float _timer;
        private bool _stopped = false;

        private void Update()
        {
            Vector3 lr = transform.localEulerAngles;
            if (!_stopped)
            {
                //lr.y = Mathf.Sin(Time.time * Mathf.PI * 1.15f) * 15.0f;
                //lr.x = Mathf.Sin(Time.time * Mathf.PI * 1.15f) * 10.0f;
                lr.y = Mathf.Sin(_timer * Mathf.PI * 1.15f + _timeOffset) * 10.0f;
                lr.y = _timer * 360.0f * 0.5f + _timeOffset;

                _timer += Time.deltaTime;
            }
            else
            {
                lr = Vector3.Lerp(ArrowRushHelper.GetNegativeAngle(lr), Vector3.zero, 0.1f);
            }

            transform.localEulerAngles = lr;
        }

        public void Stop()
        {
            _stopped = true;
        }

        private void OnEnable()
        {
            _timeOffset = Random.value * 100.0f;
            _timer = 0.0f;
            _stopped = false;
        }
    }
}