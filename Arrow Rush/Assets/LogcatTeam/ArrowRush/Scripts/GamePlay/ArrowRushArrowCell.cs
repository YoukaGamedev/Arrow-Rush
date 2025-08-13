using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushArrowCell : ArrowRushCell
    {
        public ArrowRushArrow arrow;
        public Transform radiusMarker;

        public override bool IsEmpty()
        {
            return arrow.IsEmpty();
        }

        public void ShowArrowColor(int colIndex)
        {
            arrow.ShowColor(colIndex);
        }

        public void UpdateDataFromLocal()
        {
            int col = ArrowRushLevelManager.I.levelEntity.GetRandomColor();
            arrow.ShowColor(col);
            arrow.animHandler.ShowItem(Random.value * 0.75f);
        }

        public bool CheckClick()
        {
            return (GetWMPos() - holder.position).magnitude <= GetRadius();
        }

        public bool IsSameColor(ArrowRushArrowCell g)
        {
            if (IsEmpty() || g.IsEmpty())
                return false;
            return arrow.GetColorIndex() == g.arrow.GetColorIndex();
        }

        private Vector3 GetWMPos(float offsetZ = 0.0f)
        {
            Vector3 p = ArrowRushHelper.GetWorldPos(Input.mousePosition, transform.position.z + offsetZ);

            return p;
        }

        public float GetRadius() { return (holder.position - radiusMarker.position).magnitude; }
        public float GetDistance(Vector3 wp) { return (holder.position - wp).magnitude; }
    }
}