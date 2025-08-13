using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushLevelEntity : MonoBehaviour
    {
        public ArrowRushArrowGrid arrowGrid;
        public ArrowRushTargetHandler goalHandler;

        public void SetUp(ArrowRushLevelManager levelManager)
        {
            int lvlID = ArrowRushUserData.GetLastLevel() + 1;

            getLevel:
            ArrowRushLevelDesignData orgLvlCfg = ArrowRushLevelDesignData.GetLevel(lvlID);
            // Get prev level for game run smooth
            if (orgLvlCfg == null)
            {
                lvlID = Random.Range(Mathf.RoundToInt(lvlID * 0.5f), lvlID);
                Debug.Log("Please make more levels!");

                goto getLevel;
            }

            ArrowRushLevelDesignData lvlCfg = null;
            List<int> allColors = new List<int>();

            //Make a copy to avoid org level change
            if (orgLvlCfg != null)
                lvlCfg = orgLvlCfg.MakeCopy();
            else
            {
                Debug.LogError("Please make more levels!");
            }

            //SetUp level
            {
                for (int col = 0; col < ArrowRushArrowColor.kMaxColorNumber; col++)
                {
                    allColors.Add(col);
                }

                for (int q = 0; q < lvlCfg.Targets.Length; q++)
                {
                    if (lvlCfg.Targets[q].colorIndex == -1)
                    {
                        lvlCfg.Targets[q].colorIndex = allColors[Random.Range(0, allColors.Count)];
                    }
                    _numberForSpawnList.Add(new ArrowRushLevelDesignData.SpawnProbability((int)lvlCfg.Targets[q].colorIndex, lvlCfg.Targets[q].spawnRate));
                    allColors.Remove(lvlCfg.Targets[q].colorIndex);
                }

                while (_numberForSpawnList.Count < lvlCfg.totalColor && allColors.Count != 0)
                {
                    int ranColor = allColors[Random.Range(0, allColors.Count)];

                    _numberForSpawnList.Add(new ArrowRushLevelDesignData.SpawnProbability(ranColor, 1.0f));
                    allColors.Remove(ranColor);
                }
            }

            arrowGrid.CreateGrid(lvlCfg.maxRow, lvlCfg.maxCol);
            goalHandler.SetGoalList(lvlCfg);
            levelManager.GetHud().movesHandler.SetUp(lvlCfg.movesLimit);
        }

        private void Update()
        {
            if (ArrowRushLevelManager.I.CanClick())
            {
                if (Input.GetMouseButtonDown(0))
                {
                    ArrowRushArrowCell clickArrow = CheckClick();
                    if (clickArrow != null)
                    {
                        arrowGrid.ResetAllCheck();
                        List<ArrowRushArrowCell> list = new List<ArrowRushArrowCell>();
                        list.Add(clickArrow);
                        arrowGrid.GetNeighborList(clickArrow, ref list);

                        for (int q = 0; q < list.Count; q++)
                        {
                            goalHandler.SlotHandler.AddArrow(list[q].arrow);
                            list[q].arrow.ShowColor(GetRandomColor());
                            list[q].arrow.animHandler.ShowItem(0.5f + Random.value * 0.5f);
                        }

                        arrowGrid.ResetAllCheck();
                        ArrowRushLevelManager.I.GetHud().movesHandler.OnMoves();
                    }
                }
            }
        }

        private ArrowRushArrowCell CheckClick()
        {
            ArrowRushArrowCell closestGird = GetClosetArrowClick();
            if (closestGird != null && closestGird.CheckClick())
                return closestGird;
            return null;

            //Vector3 mwp = GetWMPos();

            //for (int q = 0; q < m_arrowGrid.m_shovelGirds.Length; q++)
            //{
            //    if (!m_arrowGrid.m_shovelGirds[q].IsEmpty())
            //    {
            //        if (m_arrowGrid.m_shovelGirds[q].CheckClick())
            //        {
            //            return m_arrowGrid.m_shovelGirds[q].m_arrow;
            //        }
            //    }
            //}

            //return null;
        }

        private ArrowRushArrowCell GetClosetArrowClick()
        {
            Vector3 mwp = GetWMPos();
            ArrowRushArrowCell grid = null;

            for (int q = 0; q < arrowGrid.arrowCells.Length; q++)
            {
                if (!arrowGrid.arrowCells[q].IsEmpty())
                {
                    if (grid == null)
                        grid = arrowGrid.arrowCells[q];
                    else if (arrowGrid.arrowCells[q].GetDistance(mwp) < grid.GetDistance(mwp))
                    {
                        grid = arrowGrid.arrowCells[q];
                    }
                }
            }

            return grid;
        }

        public void OnTargetFinished(int colIndex)
        {
            for (int q = 0; q < _numberForSpawnList.Count; q++)
            {
                if (_numberForSpawnList[q].number == colIndex)
                {
                    _numberForSpawnList[q].probability = 0.9f;
                }
            }
        }

        private Vector3 GetWMPos(float offsetZ = 0.0f)
        {
            Vector3 p = ArrowRushHelper.GetWorldPos(Input.mousePosition, arrowGrid.transform.position.z + offsetZ);
            return p;
        }

        private List<ArrowRushLevelDesignData.SpawnProbability> _numberForSpawnList = new List<ArrowRushLevelDesignData.SpawnProbability>();

        public int GetRandomColor()
        {
            float total = 0.0f;
            for (int q = 0; q < _numberForSpawnList.Count; q++)
            {
                total += _numberForSpawnList[q].probability;
            }

            float ran = Random.value * total;

            for (int q = 0; q < _numberForSpawnList.Count; q++)
            {
                ran -= _numberForSpawnList[q].probability;
                if (ran <= 0.0f)
                    return _numberForSpawnList[q].number;
            }

            return _numberForSpawnList[_numberForSpawnList.Count - 1].number;
        }

        //public BricksChainClickNumberObj SpawnIndex(int index, Vector3 pos, float delayTime = -1.0f)
        //{
        //    BricksChainClickNumberObj obj = BricksChainClickPhysicLevelManager.I.m_rsManager.GetInstanceObj(index);
        //    if (obj != null)
        //    {
        //        obj.transform.position = pos;
        //        m_linkHandler.AddObj(obj);
        //        //TODO
        //        obj.SetInsideBoard();
        //    }

        //    return obj;
        //}
    }
}