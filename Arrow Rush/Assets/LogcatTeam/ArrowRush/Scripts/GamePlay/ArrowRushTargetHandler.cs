using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushTargetHandler : MonoBehaviour
    {
        public const int kMaxTargetOnScreen = 3;
        public ArrowRushArchery Archery;
        public ArrowRushTargetObj HeadTarget;
        [SerializeField] private ArrowRushTargetObj _targetPrefab;
        public ArrowRushSlotHandler SlotHandler;
        private List<ArrowRushTargetObj> _activeTargets = new List<ArrowRushTargetObj>();
        private List<ArrowRushTargetObj> _waitingTargets = new List<ArrowRushTargetObj>();

        private void Update()
        {
            if (SlotHandler.HaveArrow() && _activeTargets.Count != 0)
            {
                if (!Archery.IsShooting())
                {
                    ArrowRushArrow arrow = SlotHandler.GetAndRemoveFirst();
                    Archery.Shoot(arrow, GetTarget(arrow));
                }
            }
        }

        public void SetGoalList(ArrowRushLevelDesignData cfgs)
        {
            for (int q = 0; q < cfgs.Targets.Length; q++)
            {
                ArrowRushTargetObj targetObj = GetTargetInstance();
                targetObj.SetTarget(this, cfgs.Targets[q].colorIndex, cfgs.Targets[q].targetAmount);

                if (_activeTargets.Count < kMaxTargetOnScreen)
                {
                    _activeTargets.Add(targetObj);
                    _waitingTargets.Remove(targetObj);

                    targetObj.gameObject.SetActive(true);
                }
            }

            float maxAngle = Mathf.Abs(HeadTarget.transform.localEulerAngles.z) * 2.0f;

            if (_activeTargets.Count == 1)
                _activeTargets[0].transform.localEulerAngles = Vector3.zero;
            else
            {
                for (int q = 0; q < _activeTargets.Count; q++)
                {
                    _activeTargets[q].transform.localEulerAngles = HeadTarget.transform.localEulerAngles + Vector3.back * ((float)maxAngle / (float)_activeTargets.Count) * (q + 1);
                }
            }
        }

        public int GetTotalTargetNumber()
        {
            int total = 0;

            for (int q = 0; q < _activeTargets.Count; q++)
            {
                total += _activeTargets[q].GetTargetNumber();
            }

            return total;
        }

        public bool IsFinished()
        {
            if (_waitingTargets.Count != 0)
                return false;

            for (int q = 0; q < _activeTargets.Count; q++)
            {
                if (!_activeTargets[q].IsFinished())
                    return false;
            }

            return true;
        }

        //When target finished, and still have target on the waiting list
        //Move target out and get another in
        public void OnTargetFinished(ArrowRushTargetObj targetObj)
        {
            if (_waitingTargets.Count == 0)
                return;
            targetObj.MoveOut();
        }

        public void OnMoveOutFinished(ArrowRushTargetObj targetObj)
        {
            if (_waitingTargets.Count == 0)
                return;

            ArrowRushTargetObj nextTarget = _waitingTargets[0];

            if (_activeTargets.Contains(targetObj))
            {
                _activeTargets.Remove(targetObj);
            }

            nextTarget.gameObject.SetActive(true);
            nextTarget.transform.localEulerAngles = targetObj.transform.localEulerAngles;
            _activeTargets.Add(nextTarget);
            _waitingTargets.Remove(nextTarget);
            nextTarget.MoveIn();

            Destroy(targetObj.gameObject);
        }

        private ArrowRushTargetObj GetTarget(ArrowRushArrow arrow)
        {
            for (int q = 0; q < _activeTargets.Count; q++)
            {
                if (!_activeTargets[q].IsFinished() && _activeTargets[q].GetColIndex() == arrow.GetColorIndex())
                    return _activeTargets[q];
            }

            return HeadTarget;
        }

        private ArrowRushTargetObj GetTargetInstance()
        {
            ArrowRushTargetObj targetObj = Instantiate<ArrowRushTargetObj>(_targetPrefab, transform);

            targetObj.transform.localPosition = Vector3.zero;
            targetObj.transform.localEulerAngles = Vector3.zero;
            targetObj.transform.localScale = Vector3.one;
            targetObj.gameObject.SetActive(false);
            //Add to waiting target list
            _waitingTargets.Add(targetObj);

            return targetObj;
        }
    }
}