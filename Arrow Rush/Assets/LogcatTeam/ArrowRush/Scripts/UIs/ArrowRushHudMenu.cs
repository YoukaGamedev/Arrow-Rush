using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushHudMenu : ArrowRushMenuEntity
    {
        public ArrowRushMovesHandler movesHandler;
        public Text collectedCoinsText;

        public override void Awake()
        {
            base.Awake();
        }

        public override void Update()
        {
            base.Update();
        }

        public override void OnButtonClicked(ref Button button)
        {
            if (ShouldHide())
                return;

            if (string.Compare(button.name, "SettingsButton") == 0)
            {
                ArrowRushMenuHandler.I.GetMenu<ArrowRushSettingsMenu>().Enable(true);
            }
            else if (string.Compare(button.name, "HomeButton") == 0)
            {
                ArrowRushLevelManager.Load();
            }
            // else if (string.Compare(button.name, "SkipButton") == 0)
            // {
            //     // if (ArrowRushAdsHandler.I.IsRewardBasedVideoLoaded())
            //     // {
            //     //     ArrowRushAdsHandler.I.ShowVideoAds(0, -1, HandleOnRewaredCallBack);
            //     // }
            //     else
            //     {
            //         ArrowRushUnavailableButtonBehavior adButtonBehavior = button.GetComponent<ArrowRushUnavailableButtonBehavior>();
            //         if (adButtonBehavior != null)
            //             adButtonBehavior.StartBehaviour();
            //     }

            // }
        }

        private void HandleOnRewaredCallBack(int p, bool success)
        {
            if (success)
            {
                if (p == 0)
                {
                    ArrowRushLevelManager.I.GameFinish(true);
                    Enable(false);
                }
            }
        }
    }
}