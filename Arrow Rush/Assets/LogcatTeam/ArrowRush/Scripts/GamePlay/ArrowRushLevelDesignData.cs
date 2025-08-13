using UnityEngine;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Logcat.ArrowRush
{
    [CreateAssetMenu(fileName = "Level New", menuName = "CopyCat/New Level", order = 1)]
    public class ArrowRushLevelDesignData : ScriptableObject
    {
        public int movesLimit = 10;

        [Header("Row in Board")]
        [Range(3, ArrowRushCell.MAX_ROW)]
        public int maxRow = ArrowRushCell.MAX_ROW;

        [Header("Col in Board")]
        [Range(3, ArrowRushCell.MAX_COL)]
        public int maxCol = ArrowRushCell.MAX_COL;

        //Total color in the level
        [Header("Total Color In Level")]
        [Range(3, (int)ArrowRushArrowColor.kMaxColorNumber)]
        public int totalColor = 5;

        [Header("Target List")]
        public LevelTarget[] Targets;

        public int GetIDFromName() { return int.Parse(name.Replace("Level", "")); }

        public ArrowRushLevelDesignData MakeCopy()
        {
            ArrowRushLevelDesignData lvlCfg = Instantiate<ArrowRushLevelDesignData>(this);

            lvlCfg.maxRow = maxRow;
            lvlCfg.maxCol = maxCol;
            lvlCfg.movesLimit = movesLimit;
            lvlCfg.totalColor = totalColor;

            lvlCfg.Targets = new LevelTarget[Targets.Length];
            for (int q = 0; q < lvlCfg.Targets.Length; q++)
            {
                lvlCfg.Targets[q] = new LevelTarget(Targets[q]);
            }

            return lvlCfg;
        }

        [System.Serializable]
        public class LevelTarget
        {
            //Just leave it as _AnyColor, we will random a color for you
            public int colorIndex = -1;
            //Number of arrow color want to collect
            public int targetAmount;
            [Header("Spawn Priority [Default = 1.0] ")]
            //Spawn Priority, Default is 1.0
            [Range(0.1f, 10.0f)]
            public float spawnRate = 1.0f;

            public LevelTarget()
            {
                ResetMe();
            }

            public LevelTarget(LevelTarget orgTarget)
            {
                colorIndex = orgTarget.colorIndex;
                targetAmount = orgTarget.targetAmount;
                spawnRate = orgTarget.spawnRate;
            }

            public void ResetMe()
            {
                colorIndex = -1;
                targetAmount = 10;
                spawnRate = 1.0f;
            }
        }

        public static ArrowRushLevelDesignData GetLevel(int lvlID)
        {
            return Resources.Load<ArrowRushLevelDesignData>(string.Format("Levels/Level{0}", lvlID));
        }

        public class SpawnProbability
        {
            public int number;
            public float probability;

            public SpawnProbability(int number, float probability = 1.0f)
            {
                this.number = number;
                this.probability = probability;
            }
        }

        #region For Random level generate
        public static int GetLength(int lvl)
        {
            //float x = (float)lvl / 0.3f;
            float x = (float)lvl / 0.35f;
            //return (int)(Mathf.Pow(x, 0.175f) + 4.0f + Mathf.Sin(x));
            return (int)(Mathf.Pow(x, 0.375f) + 4.0f + Mathf.Sin(x));
        }

        public static float GetSpawnInterval(float x)
        {
            x /= 0.5f;
            return 1f / (Mathf.Pow(x, 1.2f) + 2f + Mathf.Sin(x)) * 8f;
        }

        public static int GetTaskNumber(int lvl = -1)
        {
            if (lvl == -1)
                lvl = ArrowRushUserData.GetLastLevel();

            if (lvl <= 0)
                return 1;

            float x = (float)lvl / 0.15f;
            int taskNumber = (int)(Mathf.Pow(x, 0.1125f) + 1.0f + Mathf.Sin(x));
            if (lvl > 1 && taskNumber == 1)
            {
                taskNumber += (lvl % 2) + 1;
            }
            return taskNumber;
        }

        public static int[] NumberList = { 0, 1, 2, 3, 4, 5, 6, 7 };
        public static int GetNumberIndex(int lvl = -1, int jobIndex = 0)
        {
            if (lvl == -1)
                lvl = ArrowRushUserData.GetLastLevel();

            List<int> list = new List<int>(NumberList);
            int index = lvl * MAX_ROUND + jobIndex;
            return list[index % (int)list.Count];
        }

        public static List<int> GetGoalNumberList()
        {
            List<int> list = new List<int>();

            int taskCount = GetTaskNumber();
            for (int q = 0; q < taskCount; q++)
            {
                list.Add(GetNumberIndex(-1, q));
            }

            return list;
        }

        public static int GetRandom(long seed)
        {
            //Needs the following parameters, which can be found on Wikipedia for different implementations
            //https://en.wikipedia.org/wiki/Linear_congruential_generator
            //multiplier
            long a = 1103515245;
            //increment
            long c = 12345;
            //modulus m (which is also the maximum possible random value)
            long m = (long)Mathf.Pow(2f, 31f);
            //Basic idea: seed = (a * seed + c) mod m
            seed = (a * seed + c) % m;

            //To get a value between 0 and 1
            return (int)Mathf.RoundToInt((seed / (float)m) * int.MaxValue);
        }

        public static int GetLength(int lvl, int round)
        {
            return 15;
        }

        const int MAX_ROUND = 5;
        public static int GetIndex(int lvl = -1, int round = 0)
        {
            if (lvl == -1)
                lvl = ArrowRushUserData.GetLastLevel();
            return lvl * MAX_ROUND + round;
        }

        public static int GetGoalTarget(int lvl = -1, int jobIndex = 0)
        {
            if (lvl == -1)
                lvl = ArrowRushUserData.GetLastLevel();

            int target = 1;

            int index = GetIndex(lvl, jobIndex);
            if (lvl <= 1)
                target = 1;
            else if (GetIndex(lvl, jobIndex) % 3 == 1)
                target = 2;

            return target;
        }
        #endregion
    }

#if UNITY_EDITOR

    [CustomEditor(typeof(ArrowRushLevelDesignData))]
    public class ArrowRushLevelDesignDataEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            //base.OnInspectorGUI();

            ArrowRushLevelDesignData l = (ArrowRushLevelDesignData)target;

            EditorGUI.BeginChangeCheck();

            GUILayout.Label("");
            GUILayout.Label("");

            GUILayout.Label("Game Board Size");
            GUILayout.Label("------------------------------------------------------");
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("ROW");
            GUILayout.Label("COL");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            l.maxRow = EditorGUILayout.IntField(l.maxRow);
            l.maxCol = EditorGUILayout.IntField(l.maxCol);
            EditorGUILayout.EndHorizontal();
            //GUILayout.Label("");
            GUILayout.Label("");

            GUILayout.Label(string.Format("Target Configs | MAX COLOR [{0}]", ArrowRushArrowColor.kMaxColorNumber));
            GUILayout.Label("------------------------------------------------------");
            int numberOfTarget = 1;
            if (l.Targets != null)
                numberOfTarget = l.Targets.Length;
            else
                l.Targets = new ArrowRushLevelDesignData.LevelTarget[0];

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Number of Color");
            numberOfTarget = EditorGUILayout.IntField(numberOfTarget);
            if (numberOfTarget > ArrowRushArrowColor.kMaxColorNumber)
                numberOfTarget = ArrowRushArrowColor.kMaxColorNumber;
            if (numberOfTarget < 1)
                numberOfTarget = 1;

            if (numberOfTarget != l.Targets.Length)
            {
                ArrowRushLevelDesignData.LevelTarget[] newTargets = new ArrowRushLevelDesignData.LevelTarget[numberOfTarget];

                for (int q = 0; q < newTargets.Length; q++)
                {
                    if (q < l.Targets.Length)
                        newTargets[q] = l.Targets[q];
                    else
                    {
                        newTargets[q] = new ArrowRushLevelDesignData.LevelTarget();
                        newTargets[q].ResetMe();
                    }
                }

                l.Targets = newTargets;
            }

            EditorGUILayout.EndHorizontal();

            for (int i = 0; i < l.Targets.Length; i++)
            {
                ArrowRushLevelDesignData.LevelTarget levelGoal = l.Targets[i];

                EditorGUILayout.BeginHorizontal();
                GUILayout.Label("ColorIndex");
                levelGoal.colorIndex = EditorGUILayout.IntField(levelGoal.colorIndex);
                GUILayout.Label("TargetAmount");
                levelGoal.targetAmount = EditorGUILayout.IntField(levelGoal.targetAmount);
                GUILayout.Label("SpawnRate");
                levelGoal.spawnRate = EditorGUILayout.FloatField(levelGoal.spawnRate);
                EditorGUILayout.EndHorizontal();
            }

            GUILayout.Label("");
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Moves Limit");
            l.movesLimit = EditorGUILayout.IntField(l.movesLimit);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Total Color In Level");
            l.totalColor = EditorGUILayout.IntField(l.totalColor);
            if (l.totalColor < numberOfTarget)
                l.totalColor = numberOfTarget;
            if (l.totalColor > ArrowRushArrowColor.kMaxColorNumber)
                l.totalColor = ArrowRushArrowColor.kMaxColorNumber;

            EditorGUILayout.EndHorizontal();
            GUILayout.Label("------------------------------------------------------");

            if (EditorGUI.EndChangeCheck())
            {
                Debug.Log("Dirty");
                UnityEditor.EditorUtility.SetDirty(l);
            }
        }
    }
#endif
}