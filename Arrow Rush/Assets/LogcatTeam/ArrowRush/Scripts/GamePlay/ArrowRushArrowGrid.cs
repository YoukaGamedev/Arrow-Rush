using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushArrowGrid : ArrowRushGrid
    {
        [HideInInspector]
        public ArrowRushArrowCell[] arrowCells;
        public SpriteRenderer gameBoardSprRenderer;

        public override void CreateGrid(int rowLength, int colLength)
        {
            base.CreateGrid(rowLength, colLength);

            arrowCells = new ArrowRushArrowCell[_cells.Length];
            for (int q = 0; q < _cells.Length; q++)
            {
                arrowCells[q] = _cells[q].GetComponent<ArrowRushArrowCell>();
                arrowCells[q].UpdateDataFromLocal();
            }

            //Update game board size
            if (gameBoardSprRenderer != null)
                gameBoardSprRenderer.size = new Vector2(arrowCells[0].size.x * colLength, arrowCells[0].size.y * rowLength) * 0.01f + Vector2.one * 0.5f;
        }

        public void GetNeighborList(ArrowRushArrowCell t, ref List<ArrowRushArrowCell> list, int offsetIndex = 0)
        {
            if (t.IsChecked())
                return;
            t.SetChecked();

            if (t.IsEmpty())
                return;

            for (int q = 0; q < 4; q++)
            {
                int index = (q + offsetIndex) % 4;

                ArrowRushArrowCell tt = null;
                if (index == 0)
                    tt = GetTopTile(t);
                else if (index == 1)
                    tt = GetRightTile(t);
                else if (index == 2)
                    tt = GetBottomTile(t);
                else if (index == 3)
                    tt = GetLeftTile(t);

                if (tt != null && !tt.IsEmpty() && !tt.IsChecked() && t.IsSameColor(tt))
                {
                    list.Add(tt);
                    GetNeighborList(tt, ref list);
                }
            }
        }

        public void ResetAllCheck()
        {
            for (int q = 0; q < arrowCells.Length; q++)
            {
                arrowCells[q].ResetCheck();
            }
        }

        public ArrowRushArrowCell SpawnRandomIndex(int colorIndex)
        {
            ArrowRushArrowCell gird = GetRandomEmptyGird();
            if (gird != null)
            {
                gird.ShowArrowColor(colorIndex);
            }

            return gird;
        }

        public ArrowRushArrowCell GetLeftTile(ArrowRushCell tile)
        {
            if (!IsValid(tile.row, tile.col - 1))
                return null;
            return arrowCells[GetIndex(tile.row, tile.col - 1)];
        }

        public ArrowRushArrowCell GetRightTile(ArrowRushCell tile)
        {
            if (!IsValid(tile.row, tile.col + 1))
                return null;
            return arrowCells[GetIndex(tile.row, tile.col + 1)];
        }

        public ArrowRushArrowCell GetTopTile(ArrowRushCell tile)
        {
            if (!IsValid(tile.row - 1, tile.col))
                return null;
            return arrowCells[GetIndex(tile.row - 1, tile.col)];
        }

        public ArrowRushArrowCell GetBottomTile(ArrowRushCell tile)
        {
            if (!IsValid(tile.row + 1, tile.col))
                return null;
            return arrowCells[GetIndex(tile.row + 1, tile.col)];
        }

        public bool HaveEmptyGird()
        {
            for (int q = 0; q < arrowCells.Length; q++)
            {
                if (arrowCells[q].IsEmpty())
                    return true;
            }

            return false;
        }

        public ArrowRushArrowCell GetRandomEmptyGird()
        {
            List<ArrowRushArrowCell> emptyList = new List<ArrowRushArrowCell>();

            for (int q = 0; q < arrowCells.Length; q++)
            {
                if (arrowCells[q].IsEmpty())
                    emptyList.Add(arrowCells[q]);
            }

            if (emptyList.Count != 0)
                return emptyList[Random.Range(0, int.MaxValue) % emptyList.Count];

            return null;
        }

        public ArrowRushArrowCell GetGirdByIndex(int index)
        {
            for (int q = 0; q < arrowCells.Length; q++)
            {
                if (arrowCells[q].GetIndex() == index)
                    return arrowCells[q];
            }

            return null;
        }

        public ArrowRushArrowCell GetGirdByRowCol(int row, int col)
        {
            return GetGirdByIndex(ArrowRushCell.CalculateIndex(row, col));
        }
    }
}