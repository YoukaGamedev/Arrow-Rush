using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushCollectCurrencyObj : MonoBehaviour
    {
        public int animIndex = 0;

        private float _amount;
        public void SetAmount(float amount) { _amount = amount; }
        public float GetAmount() { return _amount; }

        public void Add(ArrowRushCollectCurrencyHandler currencyHandler, float delayTimer)
        {
            StopAllCoroutines();
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
            if (animIndex == 0)
                StartCoroutine(OnAdd(currencyHandler, delayTimer));
            else if (animIndex == 1)
                StartCoroutine(OnAdd2(currencyHandler, delayTimer));
            else
                StartCoroutine(OnAdd3(currencyHandler, delayTimer));
        }

        protected virtual IEnumerator OnAdd(ArrowRushCollectCurrencyHandler currencyHandler, float delayTimer)
        {
            Vector3 orgScale = transform.localScale;
            Vector3 lp = transform.localPosition;

            if (delayTimer > 0.0f)
            {
                transform.localScale = Vector3.zero;
                yield return new WaitForSeconds(delayTimer);
                transform.localScale = orgScale;
            }

            float time = 0.0f;
            float timeFactor = 1.0f + Random.value * 0.1f;
            time = Random.value * 0.1f;
            Vector3 vel = new Vector3(Random.Range(-1.0f, 1.0f) * 1500.0f, Random.Range(0.35f, 1.0f) * 2000.0f, 0.0f) * 0.4f;
            float rotDir = Mathf.Sign(Random.value - 0.5f);
            float gravityRandom = Random.value * 0.35f;

            while (time < 0.5f)
            {
                vel += Vector3.down * 20.0f * 150.0f * 2.0f * Time.deltaTime * (currencyHandler.gravityFactor + gravityRandom);
                lp += vel * Time.deltaTime;

                transform.localPosition = lp;
                transform.localEulerAngles += Vector3.forward * vel.magnitude * Time.deltaTime * 2.0f * timeFactor * rotDir;

                time += Time.deltaTime * currencyHandler.timeFactor;
                yield return null;
            }
            time = 0.0f;

            while (transform.localPosition.magnitude >= 5.0f)
            {
                transform.localPosition = Vector3.SmoothDamp(transform.localPosition, Vector3.zero, ref vel, (1.0f - Mathf.Clamp01(time)) * 0.75f + 0.11f);
                transform.localScale = orgScale * Mathf.Clamp(transform.localPosition.magnitude / 250.0f, 0.65f, 1.0f);

                time += Time.deltaTime * 3.0f;
                yield return null;
            }


            currencyHandler.OnObjMoveEnd(this);
        }

        private IEnumerator OnAdd2(ArrowRushCollectCurrencyHandler currencyHandler, float delayTimer)
        {
            float speedFactor = 1.25f;
            Vector3 ranDir = new Vector3(Random.Range(0.1f, 1.0f) * 200.0f * Mathf.Sign(Random.value - 0.5f), Random.Range(0.1f, 1.0f) * 200.0f * Mathf.Sign(Random.value - 0.5f), 0.0f);
            Vector3 orgScale = transform.localScale;
            Vector3 orgPos = transform.localPosition;
            transform.localPosition = orgPos + ranDir * Random.value * 0.85f;
            transform.localEulerAngles = Vector3.forward * Random.value * 360.0f;

            Vector3 startedPos = transform.localPosition;
            //float moveTimer = Mathf.Min(0.9f + Mathf.Max(Random.value * 0.35f, 0.0f), 1.25f);
            float moveTimer = 0.2f + Random.value * 0.75f;
            float curveFactor = (0.05f + Random.value * 0.1f) * Mathf.Sign(Random.value - 0.5f);
            float time = 0.0f;

            while (moveTimer >= 0.0f)
            {
                transform.localScale = orgScale * ArrowRushHelper.SmoothStep(1.0f - moveTimer * 5.0f);

                moveTimer -= Time.deltaTime * speedFactor;
                yield return null;
            }

            transform.localScale = orgScale;
            yield return new WaitForSeconds(0.01f + Random.value * 0.5f);

            time = 0.0f;
            float f = 0.0f;

            while (transform.localPosition.magnitude > 0.15f * 100.0f)
            {
                f = Mathf.Clamp01(time - moveTimer);

                transform.localScale = orgScale * Mathf.Clamp((transform.localPosition.magnitude) / (1.0f * 100.0f), 0.35f, 1.0f);
                transform.localPosition = startedPos - startedPos * f + Mathf.Sin(f * Mathf.PI) * Vector3.right * startedPos.magnitude * curveFactor;

                time += Time.deltaTime * speedFactor;
                moveTimer -= Time.deltaTime * speedFactor;

                yield return null;
            }

            currencyHandler.OnObjMoveEnd(this);
        }

        private IEnumerator OnAdd3(ArrowRushCollectCurrencyHandler currencyHandler, float delayTimer)
        {
            float speedFactor = 1.5f;
            Vector3 ranDir = new Vector3(Random.Range(0.1f, 1.0f) * 200.0f * Mathf.Sign(Random.value - 0.5f), Random.Range(0.1f, 1.0f) * 200.0f * Mathf.Sign(Random.value - 0.5f), 0.0f);
            Vector3 orgScale = transform.localScale;
            Vector3 orgPos = transform.localPosition;
            transform.localPosition = orgPos + ranDir * Random.value * 0.85f;
            transform.localEulerAngles = Vector3.forward * Random.value * 360.0f;

            Vector3 startedPos = transform.localPosition;
            //float moveTimer = Mathf.Min(0.9f + Mathf.Max(Random.value * 0.35f, 0.0f), 1.25f);
            float moveTimer = 0.2f + Random.value * 0.75f;
            float curveFactor = (0.05f + Random.value * 0.1f) * Mathf.Sign(Random.value - 0.5f);
            curveFactor = 0.0f;
            float time = 0.0f;

            while (moveTimer >= 0.0f)
            {
                transform.localScale = orgScale * ArrowRushHelper.SmoothStep(1.0f - moveTimer * 5.0f);

                moveTimer -= Time.deltaTime * speedFactor;
                yield return null;
            }

            transform.localScale = orgScale;
            yield return new WaitForSeconds(0.01f + Random.value * 0.5f);

            time = 0.0f;
            float f = 0.0f;

            while (transform.localPosition.magnitude > 0.15f * 100.0f)
            {
                f = Mathf.Clamp01(time - moveTimer);

                //transform.localScale = orgScale * Mathf.Clamp((transform.localPosition.magnitude) / (1.0f * 100.0f), 0.35f, 1.0f);
                transform.localPosition = startedPos - startedPos * f + Mathf.Sin(f * Mathf.PI) * Vector3.right * startedPos.magnitude * curveFactor;

                time += Time.deltaTime * speedFactor * 1.1f;
                moveTimer -= Time.deltaTime * speedFactor;

                yield return null;
            }

            yield return new WaitForSeconds(0.15f);

            while (transform.localScale.magnitude > 0.015f)
            {
                transform.localScale *= 0.8f;
                yield return null;
            }

            currencyHandler.OnObjMoveEnd(this);
        }
    }
}