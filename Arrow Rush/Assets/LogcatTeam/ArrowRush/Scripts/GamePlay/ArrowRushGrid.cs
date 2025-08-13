using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushGrid : MonoBehaviour
    {
        public Transform cellHolder;
        public ArrowRushCell cellPrefab;
        protected int _rowLength;
        protected int _colLength;

        protected ArrowRushCell[] _cells;
        private List<ArrowRushCell> _list = new List<ArrowRushCell>();
        private List<ArrowRushCell> _activeList = new List<ArrowRushCell>();

        public ArrowRushCell GetGird(int row, int col)
        {
            if (!IsValid(row, col))
                return null;
            return _cells[GetIndex(row, col)];
        }

        public int GetIndex(int row, int col)
        {
            return row * _colLength + col;
        }

        public virtual bool CanMerge(ArrowRushCell t) { return false; }

        public bool IsValid(int row, int col)
        {
            if (row < 0 | row >= _rowLength || col < 0 || col >= _colLength)
                return false;

            return true;
        }

        public void HideEmptyGirds()
        {
            for (int q = 0; q < _cells.Length; q++)
            {
                if (_cells[q].IsEmpty())
                    _cells[q].gameObject.SetActive(false);
            }
        }

        public int GetRowLength() { return _rowLength; }
        public int GetColLength() { return _colLength; }

        public virtual void CreateGrid(int rowLength, int colLength)
        {
            // Set current row, col length for caculate
            ArrowRushCell.rowLen = rowLength;
            ArrowRushCell.colLen = colLength;

            if (_cells != null)
            {
                for (int q = 0; q < _cells.Length; q++)
                {
                    Destroy(_cells[q].gameObject);
                }
            }

            _cells = null;
            _list.Clear();
            _activeList.Clear();

            _rowLength = rowLength;
            _colLength = colLength;

            _cells = new ArrowRushCell[_rowLength * _colLength];
            Vector3 delta = new Vector3(cellPrefab.size.x / 100.0f, cellPrefab.size.y / 100.0f, 0.0f);
            Vector3 offset = new Vector3((colLength - 1) / 2.0f * -delta.x, (_rowLength - 1) / 2.0f * -delta.y, 0.0f);

            for (int row = 0; row < _rowLength; row++)
            {
                for (int col = 0; col < _colLength; col++)
                {
                    int index = ArrowRushCell.CalculateIndex(row, col);

                    _cells[index] = Instantiate<ArrowRushCell>(cellPrefab, cellHolder);
                    _cells[index].SetUp(this);
                    _cells[index].SetIndex(index);
                    _cells[index].row = row;
                    _cells[index].col = col;
                    _cells[index].transform.localPosition = offset + new Vector3(delta.x * col, delta.y * row, 0.0f);

                    _list.Add(_cells[index]);
                    _cells[index].gameObject.name = string.Format("Cell_{0}x{1}", row, col);
                }
            }

            cellHolder.localPosition = Vector3.back * 0.05f;
        }
    }
}