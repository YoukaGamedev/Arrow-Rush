using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushLogoAnim : MonoBehaviour
    {
        private Vector3 _orgLocalPos;

        private void Awake()
        {
            _orgLocalPos = transform.localPosition;
        }

        // Update is called once per frame
        void Update()
        {
            Vector3 lp = _orgLocalPos;
            lp.x += Mathf.Sin(Time.time * Mathf.PI * 0.25f + Mathf.PI * 0.5f) * 15.0f + Mathf.Cos(Time.time * Mathf.PI * 0.25f + Mathf.PI * 0.15f) * 15.0f;
            lp.y += Mathf.Cos(Time.time * Mathf.PI * 0.235f + Mathf.PI * 0.5f) * 25.0f;
            transform.localPosition = lp;
        }
    }
}