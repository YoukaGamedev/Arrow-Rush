//#define INGAME_REVIEW

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID && INGAME_REVIEW
using Google.Play.Review;
#endif

namespace Logcat.ArrowRush
{
    public class ArrowRushRateInAppReview : ArrowRushSingleton<ArrowRushRateInAppReview>
    {
        const string kInAppRated = "inapp_rated";

#if UNITY_ANDROID && INGAME_REVIEW
    private ReviewManager reviewManager;
#endif

        public void ShowReview()
        {
            if (IsRated())
                return;

            SetRated();
            StartCoroutine(OnReview());
        }

        private IEnumerator OnReview()
        {
#if UNITY_ANDROID && INGAME_REVIEW
        reviewManager = new ReviewManager();
        var requestFlowOperation = reviewManager.RequestReviewFlow();
        yield return requestFlowOperation;
        if (requestFlowOperation.Error != ReviewErrorCode.NoError)
        {
            // Log error. For example, using requestFlowOperation.Error.ToString().
            yield break;
        }
        //Google.Play.Common.PlayAsyncOperation
        var _playReviewInfo = requestFlowOperation.GetResult();

        var launchFlowOperation = reviewManager.LaunchReviewFlow(_playReviewInfo);
        yield return launchFlowOperation;
        _playReviewInfo = null; // Reset the object
        if (launchFlowOperation.Error != ReviewErrorCode.NoError)
        {
            // Log error. For example, using requestFlowOperation.Error.ToString().
            yield break;
        }
        // The flow has finished. The API does not indicate whether the user
        // reviewed or not, or even whether the review dialog was shown. Thus, no
        // matter the result, we continue our app flow.
#elif UNITY_IPHONE
        if (UnityEngine.iOS.Device.RequestStoreReview())
            yield return new WaitForSeconds(0.5f);
#else
            yield return null;
#endif
        }

        public static bool IsRated() { return PlayerPrefs.GetInt(kInAppRated, 0) == 1; }
        public static void SetRated() { PlayerPrefs.SetInt(kInAppRated, 1); }
    }
}