// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// namespace Logcat.ArrowRush
// {
//     public class ArrowRushShowingIAdMenu : ArrowRushMenuEntity
//     {
//         private static ArrowRushShowingIAdMenu _i = null;
//         const float COUNT_TIME = 1.0f;
//         public GameObject holder;
//         private bool _adShown = false;
//         private float _timeSinceAdShown = 0.0f;
//         private Color _darkCol;

//         public static ArrowRushShowingIAdMenu I
//         {
//             get
//             {
//                 if (_i == null)
//                 {
//                     _i = Instantiate<ArrowRushShowingIAdMenu>(Resources.Load<ArrowRushShowingIAdMenu>("ShowingIAdMenu"));
//                     DontDestroyOnLoad(_i.gameObject);
//                 }

//                 return _i;
//             }
//         }

//         public override void Awake()
//         {
//             base.Awake();
//             _darkCol = darkBG.color;
//         }

//         public override void Update()
//         {
//             base.Update();
//             if (IsEnabled())
//             {
//                 if (!_adShown)
//                 {
//                     if (_timer > COUNT_TIME * 1.0f || !holder.activeSelf)
//                     {
//                         _adShown = ArrowRushAdsHandler.I.ShowInterstitial(true, true);
//                         if (!_adShown)
//                         {
//                             Enable(false);
//                             Show(false);
//                             return;

//                         }
//                         else
//                         {
//                             _timeSinceAdShown = Time.time;
//                         }
//                     }
//                 }
//                 else
//                 {
//                     bool shouldSkip = false;
//                     if (Time.time - _timeSinceAdShown >= 10.0f)
//                         shouldSkip = true;

//                     if (!ArrowRushAdsHandler.I.IsInterstitialShowing() || shouldSkip)
//                     {
//                         Enable(false);
//                         Show(false);

//                         ArrowRushAdsHandler.I.ResetTimer();
//                         ArrowRushAdsHandler.I.RequestInterstitial();
//                     }
//                 }
//             }
//         }

//         public static bool ShowAd(string s, bool forceShow)
//         {
//             if (I == null)
//                 return false;
//             if (!ArrowRushAdsHandler.I.IsInterstitialLoaded())
//                 return false;
//             if (!forceShow && !ArrowRushAdsHandler.I.CanShowInterstitial())
//                 return false;
//             Debug.Log("Show Interstitial At " + s);

//             if (forceShow)
//             {
//                 I.holder.SetActive(false);
//                 Color c = I._darkCol;
//                 c.a = 0.0001f;
//                 I.darkBG.color = c;
//             }
//             else
//             {
//                 I.holder.SetActive(true);
//                 I.darkBG.color = I._darkCol;
//             }

//             I.Enable(true);
//             return true;
//         }

//         private void OnEnable()
//         {
//             _timer = 0.0f;
//             _adShown = false;
//             _timeSinceAdShown = Time.time;
//         }

//         private void OnDestroy()
//         {
//             if (_i == this)
//                 _i = null;
//         }

//         public static bool IsShowing() { return I != null && I.IsEnabled(); }
//     }
// }