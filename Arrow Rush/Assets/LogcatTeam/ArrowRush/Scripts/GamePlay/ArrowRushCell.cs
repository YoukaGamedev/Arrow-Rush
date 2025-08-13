using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushCell : MonoBehaviour
    {
        public const float SIZE = 100.0f;
        public const float BASE_SIZE = 128.0f;
        public const int MAX_ROW = 6;
        public const int MAX_COL = 9;

        // Current row, col length (just for easy access to calculate)
        public static int rowLen = MAX_ROW;
        public static int colLen = MAX_COL;

        public Transform holder;
        public Vector2 size = new Vector2(100.0f, 100.0f);

        public int row { get; set; }
        public int col { get; set; }
        private int _index = 0;
        private ArrowRushGrid _owned = null;

        private bool _checked = false;
        public bool IsChecked() { return _checked; }
        public void SetChecked() { _checked = true; }
        public void ResetCheck() { _checked = false; }

        public void SetUp(ArrowRushGrid owned)
        {
            if (holder == null)
                holder = transform;
            _owned = owned;
            //holder.localScale = new Vector3(size.x / BASE_SIZE, size.y / BASE_SIZE, 1.0f);
        }

        public ArrowRushCell GetLeft() { return _owned.GetGird(row, col - 1); }
        public ArrowRushCell GetRight() { return _owned.GetGird(row, col + 1); }
        public ArrowRushCell GetTop() { return _owned.GetGird(row + 1, col); }
        public ArrowRushCell GetBottom() { return _owned.GetGird(row - 1, col); }
        public ArrowRushCell GetTopLeft() { return _owned.GetGird(row + 1, col - 1); }
        public ArrowRushCell GetTopRight() { return _owned.GetGird(row + 1, col + 1); }
        public ArrowRushCell GetBottomLeft() { return _owned.GetGird(row - 1, col - 1); }
        public ArrowRushCell GetBottomRight() { return _owned.GetGird(row - 1, col + 1); }
        public virtual bool IsPPBlock() { return false; }

        public ArrowRushCell GetRandomEmptyTile()
        {
            List<ArrowRushCell> list = new List<ArrowRushCell>();
            ArrowRushCell t = GetLeft();
            if (t != null && t.IsEmpty())
                list.Add(t);
            t = GetRight();
            if (t != null && t.IsEmpty())
                list.Add(t);
            t = GetTop();
            if (t != null && t.IsEmpty())
                list.Add(t);
            t = GetBottom();
            if (t != null && t.IsEmpty())
                list.Add(t);

            if (list.Count == 0)
                return null;
            return list[Random.Range(0, list.Count)];
        }

        public virtual bool IsEmpty() { return true; }

        public void SetIndex(int index) { _index = index; }
        public int GetIndex() { return _index; }
        public ArrowRushGrid GetGridOwned() { return _owned; }
        public Vector3 GetPos() { return transform.position; }

        public static void GetRowColFromIndex(out int row, out int col, int index)
        {
            row = index / ArrowRushCell.colLen;
            col = index - row * ArrowRushCell.colLen;
        }

        public static int CalculateIndex(int row, int col)
        {
            return row * ArrowRushCell.colLen + col;
        }

        public static int IndexCompare(ArrowRushCell e1, ArrowRushCell e2)
        {
            return e1.GetIndex().CompareTo(e2.GetIndex());
        }
    }
}