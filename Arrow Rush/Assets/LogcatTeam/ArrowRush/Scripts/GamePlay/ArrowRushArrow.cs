using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushArrow : MonoBehaviour
    {
        public ArrowRushArrowAnim animHandler;
        public ArrowRushArrowColor[] arrowCols;
        public ArrowRushShovelRotAnim rotAnim;

        private ArrowRushArrowColor _arrowCol;

        private void Awake()
        {
            SetUp();
        }

        public void SetUp()
        {
            animHandler.SetOwned(this);
        }

        public bool IsEmpty() { return GetColorIndex() == -1; }

        public void ShowColor(int colIndex)
        {
            _arrowCol = null;
            ResetPos();

            for (int q = 0; q < arrowCols.Length; q++)
            {
                if (arrowCols[q].colIndex == colIndex)
                    _arrowCol = arrowCols[q];
                arrowCols[q].gameObject.SetActive(false);
            }

            if (_arrowCol != null)
            {
                _arrowCol.gameObject.SetActive(true);
            }
        }

        public ArrowRushArrowColor GetColor(int colIndex)
        {
            for (int q = 0; q < arrowCols.Length; q++)
            {
                if (arrowCols[q].colIndex == colIndex)
                    return arrowCols[q];
            }

            return null;
        }

        public int GetColorIndex()
        {
            if (_arrowCol == null)
                return -1;
            return _arrowCol.colIndex;
        }

        public int GetRewardCoins()
        {
            return (GetColorIndex() + 1);
        }

        public void OnShoot()
        {
            rotAnim.Stop();
        }

        public void ResetPos()
        {
            animHandler.ResetMe();
            transform.localPosition = Vector3.zero;
        }

        public void ResetMe()
        {
            ShowColor(-1);
            ResetPos();
        }
    }
}