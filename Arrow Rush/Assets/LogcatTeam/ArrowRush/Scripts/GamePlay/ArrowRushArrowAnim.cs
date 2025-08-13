using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushArrowAnim : MonoBehaviour
    {
        private bool _isInMotion = false;
        private ArrowRushArrow _owned;

        public void SetOwned(ArrowRushArrow owned) { _owned = owned; }
        public void ResetMe()
        {
            transform.localPosition = Vector3.zero;
            transform.localScale = Vector3.one;
            transform.localEulerAngles = Vector3.zero;
        }

        public bool IsInMotion() { return _isInMotion; }

        public void ShowItem(float delayTimer)
        {
            StopAllCoroutines();
            _isInMotion = true;
            transform.localScale = Vector3.zero;

            StartCoroutine(OnShowItem(delayTimer));
        }

        private IEnumerator OnShowItem(float delayTimer)
        {
            if (delayTimer > 0.0f)
                yield return new WaitForSeconds(delayTimer);

            transform.localScale = Vector3.one;
            float t = 0.0f;
            transform.localPosition = Vector3.down * (4.0f + Random.value);
            Vector3 lp = transform.localPosition;

            while (t < 1.0f)
            {
                float factor = 1.0f - t;
                transform.localPosition = lp * Mathf.Pow(factor, 0.9f);

                t += Time.deltaTime * 3.5f;
                yield return null;
            }

            transform.localPosition = Vector3.zero;
            _isInMotion = false;
        }
    }
}