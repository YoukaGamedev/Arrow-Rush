using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushTargetObj : MonoBehaviour
    {
        public bool isHead = false;
        public Animator animator;
        public Transform moveHolder;
        public ArrowRushTargetColor[] targetCols;
        public TextMesh numberText;
        public Transform targetMarker;

        private int _colIndex = -1;
        private int _targetNumber;
        private int _count;
        private ArrowRushTargetHandler _targetHandler;

        private void Update()
        {
            if (numberText != null)
                numberText.transform.localScale = Vector3.Lerp(numberText.transform.localScale, Vector3.one, 0.075f);
        }

        public void SetTarget(ArrowRushTargetHandler targetHandler, int colIndex, int targetNumber)
        {
            //gameObject.SetActive(true);
            _colIndex = colIndex;
            for (int q = 0; q < targetCols.Length; q++)
            {
                targetCols[q].gameObject.SetActive(targetCols[q].colIndex == colIndex);
            }

            _targetNumber = targetNumber;
            _count = 0;
            _targetHandler = targetHandler;

            UpdateText();
        }

        public int GetTargetNumber() { return _targetNumber; }

        public bool OnNumberRemove(int colIndex)
        {
            if (IsFinished())
                return false;

            if (colIndex == _colIndex)
            {
                OnValueChanged(1);

                return true;
            }

            return false;
        }

        public void Shoot(ArrowRushArrow arrow)
        {
            StopAllCoroutines();
            arrow.transform.SetParent(targetMarker);
            StartCoroutine(OnShoot(arrow));
        }

        private IEnumerator OnShoot(ArrowRushArrow arrow)
        {
            Vector3 lp = arrow.transform.localPosition;
            Vector3 deltaLP = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), 0.0f) * 0.5f;
            deltaLP.z = Random.value * 0.2f;

            float t = 0.0f;
            while (t <= 1.0f)
            {
                arrow.transform.localPosition = lp * Mathf.Clamp01(1.0f - t) + deltaLP * Mathf.Clamp01(t);

                t += Time.deltaTime * 10.0f;

                yield return null;
            }
            arrow.transform.localPosition = Vector3.zero + deltaLP;
            OnValueChanged(1);

            if (isHead)
            {
                // ArrowRushLevelManager.I.AddCoins(1, targetMarker.position, Vector3.zero);
                //ArrowRushLevelManager.I.AddCoins(3, targetMarker.position, Vector3.zero);
                //ArrowRushLevelManager.I.AddCoins(0, targetMarker.position, Vector3.zero);
            }
            else
            {
                //ArrowRushLevelManager.I.AddCoins(1, targetMarker.position, Vector3.zero);
                // ArrowRushLevelManager.I.AddCoins(3, targetMarker.position, Vector3.zero);
            }

            if (!IsFinished())
                animator.Play("Shoot");
            else
            {
                animator.Play("Finish");
                ArrowRushLevelManager.I.levelEntity.OnTargetFinished(_colIndex);

                if (_targetHandler != null)
                    _targetHandler.OnTargetFinished(this);
            }
        }

        public int GetColIndex() { return _colIndex; }

        private void OnValueChanged(int number)
        {
            if (IsFinished())
                return;

            _count += number;
            UpdateText();
            numberText.transform.localScale = Vector3.one * 2.5f;

            if (IsFinished())
            {
                //m_tickIcon.SetActive(true);
                numberText.text = string.Empty;
            }
        }

        private void UpdateText()
        {
            numberText.text = (_targetNumber - _count).ToString();
        }

        public bool IsFinished()
        {
            if (isHead)
                return false;
            return _count >= _targetNumber;
        }

        const float kMoveInOutTime = 0.25f;
        public void MoveIn()
        {
            moveHolder.localPosition = Vector3.up * 4.0f;
            StartCoroutine(OnMoveIn());
        }

        private IEnumerator OnMoveIn()
        {
            float t = 0.0f;
            Vector3 orgLP = moveHolder.localPosition;

            while (t < kMoveInOutTime)
            {
                moveHolder.localPosition = orgLP * ArrowRushHelper.SmoothStep(1.0f - t / kMoveInOutTime);
                t += Time.deltaTime;
                yield return null;
            }
        }

        public void MoveOut()
        {
            StartCoroutine(OnMoveOut());
        }

        private IEnumerator OnMoveOut()
        {
            float t = 0.0f;
            Vector3 orgLP = moveHolder.localPosition;

            //Wait little bit for animation
            yield return new WaitForSeconds(1.0f);

            while (t < kMoveInOutTime)
            {
                moveHolder.localPosition = orgLP + ArrowRushHelper.SmoothStep(t / kMoveInOutTime) * Vector3.up * 4.0f;

                t += Time.deltaTime;
                yield return null;
            }

            if (_targetHandler != null)
                _targetHandler.OnMoveOutFinished(this);
        }
    }
}