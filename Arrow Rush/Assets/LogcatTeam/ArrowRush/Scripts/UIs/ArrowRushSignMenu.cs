// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;

// namespace Logcat.ArrowRush
// {
//     public class ArrowRushSignMenu : ArrowRushMenuEntity
//     {
//         public ArrowRushDailyRewardNode[] nodes;
//         public ArrowRushCollectCurrencyHandler coinCollectHandler;

//         public override void Awake()
//         {
//             for (int q = 0; q < nodes.Length; q++)
//             {
//                 nodes[q].SetUp(q);
//             }
//             coinCollectHandler.SetCallBack(OnCurrencyCollectedCallback);

//             base.Awake();
//         }

//         private void OnCurrencyCollectedCallback(float number, uint currencyIndex)
//         {
//             ArrowRushUserData.AddCoins(number);
//         }

//         public override void Update()
//         {
//             base.Update();
//         }

//         private void OnEnable()
//         {
//             for (int q = 0; q < nodes.Length; q++)
//             {
//                 nodes[q].UpdateStatus(GetConsecutiveDays());
//             }
//         }

//         private IEnumerator OnCollect()
//         {
//             while (coinCollectHandler.IsShowing())
//                 yield return null;

//             yield return new WaitForEndOfFrame();
//             Enable(false);
//             Show(false);
//         }

//         public override void OnButtonClicked(ref Button button)
//         {
//             if (coinCollectHandler.IsShowing())
//                 return;

//             base.OnButtonClicked(ref button);
//             if (string.Compare(button.name, "ClaimButton") == 0)
//             {
//                 ArrowRushDailyRewardNode rewardNode = button.GetComponentInParent<ArrowRushDailyRewardNode>();
//                 if (rewardNode != null)
//                 {
//                     IncreaseConsecutiveDays();
//                     coinCollectHandler.AddObjs(rewardNode.rewardAmount, ArrowRushHelper.GetMidScreenPos());
//                     StartCoroutine(OnCollect());
//                 }
//             }
//             else if (string.Compare(button.name, "ExitButton") == 0)
//             {
//                 Enable(false);
//                 Show(false);
//             }
//         }

//         #region data
//         const string TAG = "sign_";
//         const string CONSECUTIVE_DAYS = TAG + "consecutive_days";
//         public static void IncreaseConsecutiveDays()
//         {
//             int day = GetConsecutiveDays();
//             if (day >= 7)
//                 day = 1;
//             else
//                 day += 1;
//             PlayerPrefs.SetInt(CONSECUTIVE_DAYS, day);
//             SetLastDay(System.DateTime.Today.ToString());
//         }

//         public static int GetConsecutiveDays() { return PlayerPrefs.GetInt(CONSECUTIVE_DAYS, 0); }
//         private static bool IsTodaySameLastDay() { return string.Compare(System.DateTime.Today.ToString(), GetLastDay()) == 0; }
//         public static bool ShouldShowDailyReward() { return GetGameRun() > 1 && !IsTodaySameLastDay(); }

//         const string LAST_DAY = TAG + "last_day";
//         public static string GetLastDay() { return PlayerPrefs.GetString(LAST_DAY, ""); }
//         public static void SetLastDay(string lastDay) { PlayerPrefs.SetString(LAST_DAY, lastDay); }

//         const string GAME_RUN = TAG + "game_run";
//         private static int _gameRun = -1;
//         public static int GetGameRun()
//         {
//             //Increase game run for fist open
//             if (_gameRun == -1)
//             {
//                 _gameRun = PlayerPrefs.GetInt(GAME_RUN, 0);
//                 PlayerPrefs.SetInt(GAME_RUN, ++_gameRun);
//             }

//             return _gameRun;
//         }
//         #endregion //data
//     }
// }