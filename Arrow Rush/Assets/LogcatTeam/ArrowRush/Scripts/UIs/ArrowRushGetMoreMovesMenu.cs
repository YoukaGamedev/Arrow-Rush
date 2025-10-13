using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using System.Collections.Generic;

namespace Logcat.ArrowRush
{
    public class ArrowRushGetMoreMovesMenu : ArrowRushMenuEntity
    {
        const int PRICE = 500;
        const int MOVES = 10;

        public ArrowRushUnavailableButtonBehavior buyButtonBehavior;
        public ArrowRushUnavailableButtonBehavior videoAdsBehavior;
        public Text priceText;
        public Text descText;

        public override void Awake()
        {
            base.Awake();

            priceText.text = string.Format("{0}", PRICE);
            descText.text = string.Format("Get {0} more moves!", MOVES);
        }

        public override void Update()
        {
            base.Update();
        }

        private void OnEnable()
        {
            //Show buy button when user have enough coins to buy and hide video ads button
            buyButtonBehavior.gameObject.SetActive(ArrowRushUserData.GetCoins() >= PRICE);
            videoAdsBehavior.gameObject.SetActive(!buyButtonBehavior.gameObject.activeSelf);
        }

        public override void OnButtonClicked(ref Button button)
        {
            base.OnButtonClicked(ref button);

            if (button.name == "ContinueButton" || button.name == "ExitButton" || button.name == "ReplayButton")
            {
                Enable(false);
                Show(false);

                ArrowRushLevelManager.Load();
            }
            else if (button.name == "BuyMovesButton")
            {
                if (ArrowRushUserData.GetCoins() >= PRICE)
                {
                    ArrowRushLevelManager.I.OnAddMoreMoves(MOVES);
                    Enable(false);
                    ArrowRushUserData.RemoveCoins(PRICE);
                }
                else
                {
                    buyButtonBehavior.StartBehaviour();
                }
            }
            // else if (button.name == "WatchAdsMovesButton")
            // {
            //     // if (ArrowRushAdsHandler.I.IsRewardBasedVideoLoaded())
            //     // {
            //     //     ArrowRushAdsHandler.I.ShowVideoAds(0, -1, OnVideoRewardedCallback);
            //     // }
            //     if
            //     {
            //         videoAdsBehavior.StartBehaviour();
            //     }
            // }
        }

        private void OnVideoRewardedCallback(int p, bool success)
        {
            if (success)
            {
                ArrowRushLevelManager.I.OnAddMoreMoves(MOVES);
                Enable(false);
            }
        }
    }
}