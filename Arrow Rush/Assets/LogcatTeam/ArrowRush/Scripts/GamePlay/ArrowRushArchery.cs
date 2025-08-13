using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushArchery : MonoBehaviour
    {
        public const float kSpeedFactor = 7.5f;

        public Animator animator;
        public Transform arrowRoot;
        public Transform arrowMarker;
        public Transform arrowHolder;
        private ArrowRushArrow _currArrow;

        private void LateUpdate()
        {
            arrowMarker.position = arrowRoot.position;
        }

        public void Shoot(ArrowRushArrow arrow, ArrowRushTargetObj target)
        {
            StopAllCoroutines();

            _currArrow = arrow;
            _currArrow.OnShoot();
            _currArrow.transform.SetParent(arrowHolder);
            StartCoroutine(OnShoot(target));
        }

        private IEnumerator OnShoot(ArrowRushTargetObj target)
        {
            Vector3 lp = _currArrow.transform.localPosition;
            Vector3 ls = _currArrow.transform.localScale;
            Vector3 lr = ArrowRushHelper.GetNegativeAngle(_currArrow.transform.localEulerAngles);
            Vector3 archeryRot = ArrowRushHelper.GetNegativeAngle(transform.localEulerAngles);
            Vector3 targetRot = ArrowRushHelper.GetNegativeAngle(target.transform.localEulerAngles);

            float t = 0.0f;
            float factor = 0.0f;

            while (factor < 1.0f)
            {
                factor = ArrowRushHelper.SmoothStep(t);
                _currArrow.transform.localPosition = lp * (1.0f - factor);
                _currArrow.transform.localEulerAngles = lr * (1.0f - factor);
                _currArrow.transform.localScale = ls + (Vector3.one - ls) * factor;
                transform.localEulerAngles = archeryRot + (targetRot - archeryRot) * Mathf.Clamp01(factor * 1.1f);

                t += Time.deltaTime * kSpeedFactor * ArrowRushLevelManager.SpeedFactor;

                yield return null;
            }

            animator.speed = 1.65f * kSpeedFactor;
            animator.Play("PreShoot", 0);
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            while (animator.GetCurrentAnimatorStateInfo(0).IsName("PreShoot"))
                yield return null;

            _currArrow.transform.localPosition = Vector3.zero;
            target.Shoot(_currArrow);
            yield return new WaitForSeconds(0.1f / ArrowRushLevelManager.SpeedFactor);
            _currArrow = null;
        }

        public bool IsShooting()
        {
            return _currArrow != null;
        }
    }
}