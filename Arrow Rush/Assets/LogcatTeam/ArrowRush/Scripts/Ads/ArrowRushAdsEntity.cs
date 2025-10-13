// using UnityEngine;

// namespace Logcat.ArrowRush
// {
//     public abstract class ArrowRushAdsEntity
//     {
//         public enum GDAds
//         {
//             Invalid = -1,

//             Unity,

//             Count
//         };

//         public delegate void OnVideoResult(bool sussces, bool finished);
//         public OnVideoResult OnVideoResultCallBack;

//         [HideInInspector] public GDAds AdsType = GDAds.Invalid;
//         protected AdStatus _bannerStatus = AdStatus.Invalid;
//         protected AdStatus _interstitialStatus = AdStatus.Invalid;
//         protected AdStatus _videoStatus = AdStatus.Invalid;
//         protected AdStatus _nativeStatus = AdStatus.Invalid;

//         public void OnInterstitialEnd()
//         {
//             ArrowRushAdsHandler.I.ResetTimer();
//         }
//         public abstract void RequestInterstitial();
//         public abstract bool ShowInterstitial(bool bRequestNew);
//         public abstract bool IsInterstitialLoaded();
//         public virtual bool IsInterstitialShowing() { return _interstitialStatus == AdStatus.Started; }

//         public abstract bool RequestRewardBasedVideo();
//         public abstract bool ShowRewardBasedVideo(bool bRequestNew);
//         public abstract bool IsRewardedVideoLoaded();
//         public virtual bool IsRewardedVideoShowing() { return _videoStatus == AdStatus.Started; }

//         public abstract void OnApplicationPause(bool isPaused);

//         public abstract bool ShowBanner();
//         public abstract void HideBanner();
//         public abstract void Start();
//         //public abstract void Awake();
//         public abstract void OnUpdate();

//         protected bool _isRewarded = false;
//         public void OnRewarded()
//         {
//             _isRewarded = true;
//             if (OnVideoResultCallBack != null)
//                 OnVideoResultCallBack(IsRewarded(), false);
//         }
//         public void ResetRewarded() { _isRewarded = false; }
//         public bool IsRewarded() { return _isRewarded; }
//     }
// }