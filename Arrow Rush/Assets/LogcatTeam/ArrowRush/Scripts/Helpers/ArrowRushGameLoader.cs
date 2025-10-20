using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushGameLoader : MonoBehaviour
    {
        public ArrowRushMenuHandler UIPrefab;

        protected virtual void Awake()
        {
            Input.multiTouchEnabled = false;
            Application.targetFrameRate = 60;

#if _FINALVER && !UNITY_EDITOR
            Debug.unityLogger.logEnabled = false;
#endif //_FINALVE

            ArrowRushRateInAppReview.Initialize();
            // ArrowRushAdsHandler.Initialize();
            if (ArrowRushMenuHandler.I == null && UIPrefab != null)
                Instantiate<ArrowRushMenuHandler>(UIPrefab);
        }

        // protected virtual void Start()
        // {
        //     ArrowRushAdsHandler.Initialize();
        // }/
    }
}