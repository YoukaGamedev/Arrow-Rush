// using UnityEngine;
// using System.Collections;
// using System.Collections.Generic;
// using System;

// namespace Logcat.ArrowRush
// {
//     public enum VIDEO_AD_STATUS
//     {
//         INVALID = -1,
//         WAITTING,
//         FAILED,
//         SUCCESS,
//     };

//     public enum AdStatus
//     {
//         Invalid = -1,
//         Requesting,
//         Loaded,
//         FailedToLoad,
//         Opened,
//         Started,
//         Closed,
//         Shown,
//         LeavingApplication,
//     };

//     public class ArrowRushAdsHandler : ArrowRushSingleton<ArrowRushAdsHandler>
//     {
//         public delegate void OnVideoResult(bool sussces, bool finished);
//         public OnVideoResult onVideoResult;

//         private VIDEO_AD_STATUS _videoResult = VIDEO_AD_STATUS.INVALID;
//         private List<ArrowRushAdsEntity> _adsList = new List<ArrowRushAdsEntity>();
//         private bool _firstAdShow = true;
//         private bool _isBannerShowing = false;

//         private void Awake()
//         {
//             InitAd();
//         }

//         private void Start()
//         {
//             RequestInterstitial();
//             RequestRewaredVideo();
//             ResetTimer(5);

//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 _adsList[q].Start();
//             }
//         }

//         public void InitAd()
//         {
//             if (initializedData)
//                 return;

//             for (int q = 0; q < (int)ArrowRushAdsEntity.GDAds.Count; q++)
//             {
//                 AddSourceAds(new ArrowRushAdsSourceHandler((ArrowRushAdsEntity.GDAds)q));
//             }

//             initializedData = true;
//             _isBannerShowing = false;
//             HideBanner();
//         }

//         public void AddSourceAds(ArrowRushAdsEntity adsEntity)
//         {
//             if (adsEntity != null && !_adsList.Contains(adsEntity))
//             {
//                 Debug.Log("Initialize Ads " + adsEntity.AdsType);
//                 _adsList.Add(adsEntity);
//                 adsEntity.OnVideoResultCallBack += OnVideoResultCallback;
//             }
//         }

//         private void Update()
//         {
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 _adsList[q].OnUpdate();
//             }

//             UpdateVideoAd();
//         }

//         public void ShowBanner()
//         {
//             if (!initializedData || !RemoteCfgs.IsAdOn())
//                 return;

//             _isBannerShowing = false;
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].ShowBanner())
//                 {
//                     _isBannerShowing = true;
//                     return;
//                 }
//             }
//         }

//         public void HideBanner()
//         {
//             if (!initializedData)
//                 return;

//             _isBannerShowing = false;
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 _adsList[q].HideBanner();
//             }
//         }

//         public bool IsBannerShowing() { return _isBannerShowing; }

//         public bool ShowInterstitial(bool bRequestNew, bool mustShow = false)
//         {
//             if (!ShouldShowInsterstitial() && !mustShow)
//                 return false;
//             if (!IsInterstitialLoaded())
//             {
//                 if (bRequestNew)
//                     RequestInterstitial();
//                 return false;
//             }
//             ArrowRushAdsEntity ads = GetIAvailable();
//             if (ads != null)
//             {
//                 if (ads.ShowInterstitial(bRequestNew))
//                 {
//                     OnShowAd();
//                     return true;
//                 }
//             }
//             else if (bRequestNew)
//             {
//                 RequestInterstitial();
//             }
//             return false;
//         }

//         private ArrowRushAdsEntity GetIAvailable()
//         {
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].IsInterstitialLoaded())
//                     return _adsList[q];
//             }
//             return null;
//         }

//         private ArrowRushAdsEntity GetAds(ArrowRushAdsEntity.GDAds adsType)
//         {
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].AdsType == adsType)
//                     return _adsList[q];
//             }
//             return null;
//         }

//         private int _lastAdsTime;
//         public bool ShouldShowInsterstitial()
//         {
//             if (!RemoteCfgs.IsAdOn())
//                 return false;
//             if (!initializedData)
//                 return false;

//             int seconds = RemoteCfgs.GetFreqAd();
//             if (_firstAdShow)
//                 seconds = RemoteCfgs.GetFirstAd();

//             if (((int)Time.time - _lastAdsTime) >= seconds)
//                 return true;

//             return false;
//         }

//         public void OnShowAd()
//         {
//             _firstAdShow = false;
//             ResetTimer(5);
//         }

//         public void ResetTimer(int extraDelay = 0)
//         {
//             _lastAdsTime = (int)Time.time + extraDelay;
//             Debug.Log("ResetICount " + RemoteCfgs.GetFreqAd() + extraDelay);
//         }

//         public bool CanShowInterstitial()
//         {
//             return (ShouldShowInsterstitial() && IsInterstitialLoaded());
//         }

//         public bool IsInterstitialLoaded()
//         {
//             if (!initializedData)
//                 return false;
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].IsInterstitialLoaded())
//                     return true;
//             }
//             return false;
//         }

//         public bool IsInterstitialShowing()
//         {
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].IsInterstitialShowing())
//                     return true;
//             }
//             return false;
//         }

//         public void RequestInterstitial()
//         {
//             if (!initializedData || !RemoteCfgs.IsAdOn())
//                 return;
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (!_adsList[q].IsInterstitialLoaded())
//                     _adsList[q].RequestInterstitial();
//             }
//         }

//         public void ShowRewardBasedVideo(bool bRequestNew = false)
//         {
//             if (!initializedData)
//                 return;
//             ArrowRushAdsEntity ads = GetRVAvailable();
//             if (ads != null)
//             {
//                 if (ads.ShowRewardBasedVideo(bRequestNew))
//                 {
//                     _showingVideoAdd = true;
//                     _showVideoAddFinished = false;
//                     _videoResult = VIDEO_AD_STATUS.WAITTING;
//                 }
//             }
//         }

//         public bool IsRewardBasedVideoLoaded()
//         {
// #if UNITY_EDITOR
//             return true;
// #else
//         if (!initializedData)
//             return false;
//         for (int q = 0; q < _adsList.Count; q++)
//         {
//             if (_adsList[q].IsRewardedVideoLoaded())
//                 return true;
//         }
//         return false;
// #endif
//         }

//         public void RequestRewaredVideo()
//         {
//             if (!initializedData)
//                 return;
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (!_adsList[q].IsRewardedVideoLoaded())
//                     _adsList[q].RequestRewardBasedVideo();
//             }
//         }

//         public bool IsRewaredVideoShowing()
//         {
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].IsRewardedVideoShowing())
//                     return true;
//             }
//             return false;
//         }

//         private ArrowRushAdsEntity GetRVAvailable()
//         {
//             for (int q = 0; q < _adsList.Count; q++)
//             {
//                 if (_adsList[q].IsRewardedVideoLoaded())
//                     return _adsList[q];
//             }
//             return null;
//         }

//         public bool IsRewaredVideoShown()
//         {
//             return _videoResult == VIDEO_AD_STATUS.SUCCESS;
//         }

//         public bool IsRewaredVideoFinished()
//         {
//             return _showingVideoAdd && _showVideoAddFinished;
//         }

//         public void ResetRewardedVideoFlags()
//         {
//             _showingVideoAdd = false;
//             _showVideoAddFinished = false;
//             _videoResult = VIDEO_AD_STATUS.INVALID;
//         }

//         public void OnVideoResultCallback(bool success, bool finished)
//         {
//             if (_videoResult != VIDEO_AD_STATUS.SUCCESS)
//             {
//                 if (success)
//                     _videoResult = VIDEO_AD_STATUS.SUCCESS;
//                 else
//                     _videoResult = VIDEO_AD_STATUS.FAILED;
//             }

//             if (!_showVideoAddFinished)
//                 _showVideoAddFinished = finished;
//         }

//         #region HandleCallback
//         public delegate void OnRewaredCallBack(int p, bool success);
//         protected int _videoAdsPosition = -1;
//         protected int _videoAdsExtraData = -1;
//         protected bool _waittingForVideo = false;
//         private float _timeSinceFinished = 0.0f;
//         private bool _showVideoAddFinished = false;
//         private bool _showingVideoAdd = false;

//         protected OnRewaredCallBack _rewaredCallBack = null;

//         public static bool IsShowingAds() { return I._waittingForVideo; }

//         private void UpdateVideoAd()
//         {
//             //// Handle rewarded video
//             if (_waittingForVideo)
//             {
//                 if (ArrowRushAdsHandler.I.IsRewaredVideoFinished())
//                 {
//                     //Wait for a little time
//                     //Some case reward come after ad closed
//                     if (_timeSinceFinished >= 0.1f)
//                     {
//                         OnRewared(ArrowRushAdsHandler.I.IsRewaredVideoShown());
//                     }
//                     _timeSinceFinished += Time.deltaTime;
//                 }
//                 else
//                 {
//                     _timeSinceFinished = 0.0f;
//                 }
//             }
//         }

//         public bool ShowVideoAds(int p, int extraData = -1, OnRewaredCallBack callBack = null)
//         {
//             bool ret = false;
//             _rewaredCallBack = callBack;
//             _videoAdsPosition = -1;
//             _videoAdsExtraData = -1;
//             _timeSinceFinished = 0.0f;

//             if (!ArrowRushAdsHandler.I.IsRewardBasedVideoLoaded())
//             {
//                 ret = false;
//             }
//             else
//             {
//                 _waittingForVideo = true;
//                 _videoAdsPosition = p;
//                 _videoAdsExtraData = extraData;
//                 ArrowRushAdsHandler.I.ShowRewardBasedVideo();
//                 ret = true;
//             }

// #if UNITY_EDITOR
//             OnRewared(true);
// #endif
//             return ret;
//         }

//         protected void OnRewared(bool success)
//         {
//             _waittingForVideo = false;
//             ArrowRushAdsHandler.I.ResetRewardedVideoFlags();
//             ArrowRushAdsHandler.I.RequestRewaredVideo();
//             ArrowRushAdsHandler.I.ResetTimer();

//             if (_rewaredCallBack != null)
//                 _rewaredCallBack(_videoAdsPosition, success);

//             _videoAdsPosition = -1;
//             _videoAdsExtraData = -1;
//             _rewaredCallBack = null;
//         }
//         #endregion

//         #region RemoteCfgs
//         public class RemoteCfgs
//         {
//             public const int ad_on = 1;
//             public const int first_ad = 90;
//             public const int freq_ad = 60;

//             public static int GetFirstAd() { return first_ad; }
//             public static int GetFreqAd() { return freq_ad; }
//             //Except rewarded video ads
//             public static bool IsAdOn() { return ad_on != 0; }
//         }
//         #endregion
//     }
// }