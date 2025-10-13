// //#define USE_UNITYADS

// using System;
// using UnityEngine;

// #if USE_UNITYADS
// using UnityEngine.Advertisements;
// #endif

// namespace Logcat.ArrowRush
// {
//     public class ArrowRushAdsSourceHandler : ArrowRushAdsEntity
// #if USE_UNITYADS
//         , IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
// #endif
//     {
// #if USE_UNITYADS
// #if UNITY_ANDROID
//         private const string BANNER_PLACEMENT = "Banner_Android";
//         private const string VIDEO_PLACEMENT = "Interstitial_Android";
//         private const string REWARDED_VIDEO_PLACEMENT = "Rewarded_Android";
// #else
//         private const string BANNER_PLACEMENT = "Banner_iOS";
//         private const string VIDEO_PLACEMENT = "Interstitial_iOS";
//         private const string REWARDED_VIDEO_PLACEMENT = "Rewarded_iOS";
// #endif
// #endif

//         public ArrowRushAdsSourceHandler(GDAds adsType)
//         {
//             AdsType = adsType;
//             Debug.Log("Initialize Ads " + AdsType.ToString());

//             bool debug = true;
// #if _FINALVER
//             debug = false;
// #endif
//             if (adsType == GDAds.Unity)
//             {
//                 string id = ArrowRushAdsSettings.GetUnityAppID();
// #if USE_UNITYADS
//                 if (!string.IsNullOrEmpty(id))
//                     Advertisement.Initialize(id, debug, this);
// #endif
//             }
//         }

//         public override void RequestInterstitial()
//         {
//             if (!ShouldGetNewAd(_interstitialStatus))
//                 return;

//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 Advertisement.Load(VIDEO_PLACEMENT, this);
// #endif
//             }
//         }

//         public override bool RequestRewardBasedVideo()
//         {
//             if (!ShouldGetNewAd(_videoStatus))
//                 return false;

//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 Advertisement.Load(REWARDED_VIDEO_PLACEMENT, this);
//                 return true;
// #endif
//             }

//             return false;
//         }

//         public override bool ShowInterstitial(bool bRequestNew)
//         {
//             if (!IsInterstitialLoaded())
//                 return false;
//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 Advertisement.Show(VIDEO_PLACEMENT, this);
//                 return true;
// #endif
//             }

//             return false;
//         }

//         public override bool IsInterstitialLoaded()
//         {
//             return _interstitialStatus == AdStatus.Loaded;
//         }

//         public override bool ShowRewardBasedVideo(bool bRequestNew)
//         {
//             if (!IsRewardedVideoLoaded())
//                 return false;
//             Debug.Log(AdsType + "ShowRewardBasedVideo");

//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 _videoStatus = AdStatus.Started;
//                 Advertisement.Show(REWARDED_VIDEO_PLACEMENT, this);
//                 return true;
// #endif
//             }

//             return false;
//         }

//         public override bool IsRewardedVideoLoaded()
//         {
//             return _videoStatus == AdStatus.Loaded;
//         }

//         public override bool IsRewardedVideoShowing()
//         {
//             return _videoStatus == AdStatus.Started;
//         }

//         bool ShouldGetNewAd(AdStatus nStatus)
//         {
//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 if (!Advertisement.isInitialized)
//                     return false;
// #endif
//             }
//             if (nStatus == AdStatus.Requesting)
//                 return false;
//             if (nStatus == AdStatus.FailedToLoad || nStatus == AdStatus.Closed || nStatus == AdStatus.Invalid || nStatus == AdStatus.Shown)
//                 return true;
//             return false;
//         }

//         public override void OnApplicationPause(bool isPaused)
//         {
//         }

//         public override bool IsInterstitialShowing()
//         {
//             return _interstitialStatus == AdStatus.Started;
//         }

//         public override bool ShowBanner()
//         {
//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
//                 Advertisement.Banner.Show(BANNER_PLACEMENT);

//                 return true;
// #endif
//             }

//             return false;
//         }

//         public override void HideBanner()
//         {
//             if (AdsType == GDAds.Unity)
//             {
// #if USE_UNITYADS
//                 Advertisement.Banner.Hide();
// #endif
//             }
//         }

//         public override void Start()
//         {
//         }

//         public override void OnUpdate()
//         {
//         }

//         //Interface Implementations
//         //Callback handlers

// #if USE_UNITYADS
//         void AdCallbackhandler(ShowResult result)
//         {
//             Debug.Log(AdsType + result.ToString());

//             switch (result)
//             {
//                 case ShowResult.Finished:
//                     {
//                         _videoStatus = AdStatus.Shown;
//                         if (OnVideoResultCallBack != null)
//                             OnVideoResultCallBack(true, true);
//                     }
//                     break;
//                 case ShowResult.Skipped:
//                     {
//                         _videoStatus = AdStatus.Closed;
//                         if (OnVideoResultCallBack != null)
//                             OnVideoResultCallBack(false, true);
//                     }
//                     break;
//                 case ShowResult.Failed:
//                     {
//                         _videoStatus = AdStatus.Closed;
//                         if (OnVideoResultCallBack != null)
//                             OnVideoResultCallBack(false, true);
//                     }
//                     break;
//             }
//         }

//         public void OnInitializationComplete()
//         {
//             Debug.Log("Init Success");

//             RequestInterstitial();
//             RequestRewardBasedVideo();
//             Advertisement.Load(BANNER_PLACEMENT, this);
//         }

//         public void OnInitializationFailed(UnityAdsInitializationError error, string message)
//         {
//             Debug.Log($"Init Failed: [{error}]: {message}");
//         }

//         public void OnUnityAdsAdLoaded(string placementId)
//         {
//             Debug.Log($"Load Success: {placementId}");

//             if (IsBannerAds(placementId))
//                 _bannerStatus = AdStatus.Loaded;
//             else if (IsInterstitialAds(placementId))
//                 _interstitialStatus = AdStatus.Loaded;
//             else if (IsRewardedVideoAds(placementId))
//                 _videoStatus = AdStatus.Loaded;
//         }

//         public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
//         {
//             Debug.Log($"Load Failed: [{error}:{placementId}] {message}");

//             if (IsBannerAds(placementId))
//                 _bannerStatus = AdStatus.FailedToLoad;
//             else if (IsInterstitialAds(placementId))
//                 _interstitialStatus = AdStatus.FailedToLoad;
//             else if (IsRewardedVideoAds(placementId))
//                 _videoStatus = AdStatus.FailedToLoad;
//         }

//         public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
//         {
//             Debug.Log($"OnUnityAdsShowFailure: [{error}]: {message}");

//             if (IsBannerAds(placementId))
//                 _bannerStatus = AdStatus.FailedToLoad;
//             else if (IsInterstitialAds(placementId))
//                 _interstitialStatus = AdStatus.FailedToLoad;
//             else if (IsRewardedVideoAds(placementId))
//                 _videoStatus = AdStatus.FailedToLoad;
//         }

//         public void OnUnityAdsShowStart(string placementId)
//         {
//             Debug.Log($"OnUnityAdsShowStart: {placementId}");
//         }

//         public void OnUnityAdsShowClick(string placementId)
//         {
//             Debug.Log($"OnUnityAdsShowClick: {placementId}");
//         }

//         public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
//         {
//             Debug.Log($"OnUnityAdsShowComplete: [{showCompletionState}]: {placementId}");

//             if (showCompletionState == UnityAdsShowCompletionState.COMPLETED)
//             {
//                 if (IsBannerAds(placementId))
//                 {
//                     _bannerStatus = AdStatus.Shown;
//                 }
//                 else if (IsInterstitialAds(placementId))
//                 {
//                     _interstitialStatus = AdStatus.Shown;
//                 }
//                 else if (IsRewardedVideoAds(placementId))
//                 {
//                     _videoStatus = AdStatus.Shown;
//                     if (OnVideoResultCallBack != null)
//                         OnVideoResultCallBack(true, true);
//                 }
//             }
//             else
//             {
//                 if (IsBannerAds(placementId))
//                 {
//                     _bannerStatus = AdStatus.Closed;
//                 }
//                 else if (IsInterstitialAds(placementId))
//                 {
//                     _interstitialStatus = AdStatus.Closed;
//                 }
//                 else if (IsRewardedVideoAds(placementId))
//                 {
//                     _videoStatus = AdStatus.Closed;
//                     if (OnVideoResultCallBack != null)
//                         OnVideoResultCallBack(false, true);
//                 }
//             }
//         }

//         public bool IsBannerAds(string placementId) { return string.Compare(placementId, BANNER_PLACEMENT) == 0; }
//         public bool IsInterstitialAds(string placementId) { return string.Compare(placementId, VIDEO_PLACEMENT) == 0; }
//         public bool IsRewardedVideoAds(string placementId) { return string.Compare(placementId, REWARDED_VIDEO_PLACEMENT) == 0; }
// #endif
//     }
// }