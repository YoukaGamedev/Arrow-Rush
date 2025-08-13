using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushSlotHandler : MonoBehaviour
    {
        const float kArrowOffset = 0.1f;

        public Transform holder;
        public ArrowRushArrow arrowPrefab;
        private List<ArrowRushArrow> _list = new List<ArrowRushArrow>();

        private void Update()
        {
            for (int q = 0; q < _list.Count; q++)
            {
                Transform tm = _list[q].transform;
                Vector3 desiredLP = Vector3.right * q * kArrowOffset;
                tm.localPosition = Vector3.Lerp(tm.localPosition, desiredLP, 0.1f);
            }

#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.A))
            {
                AddArrowTest();
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                ArrowRushArrow arrow = GetAndRemoveFirst();
                Destroy(arrow.gameObject);
            }
#endif
        }

        public void AddArrow(ArrowRushArrow boardArrow)
        {
            ArrowRushArrow arrow = GetArrow();
            arrow.ShowColor(boardArrow.GetColorIndex());
            arrow.transform.localPosition = GetLastLocalPos() + Vector3.right * kArrowOffset;
            arrow.transform.position = boardArrow.transform.position;

            _list.Add(arrow);
        }

        public void AddArrowTest()
        {
            ArrowRushArrow arrow = GetArrow();
            arrow.ShowColor(Random.Range(0, 7));
            arrow.transform.localPosition = GetLastLocalPos() + Vector3.right * kArrowOffset;

            _list.Add(arrow);
        }

        public ArrowRushArrow GetAndRemoveFirst()
        {
            if (_list.Count == 0)
                return null;

            ArrowRushArrow arrow = _list[0];
            _list.RemoveAt(0);

            return arrow;
        }

        public bool HaveArrow() { return _list.Count != 0; }

        private Vector3 GetLastLocalPos()
        {
            if (_list.Count == 0)
                return Vector3.zero;
            return _list[_list.Count - 1].transform.localPosition;
        }

        private ArrowRushArrow GetArrow()
        {
            return Instantiate<ArrowRushArrow>(arrowPrefab, holder);
        }
    }
}