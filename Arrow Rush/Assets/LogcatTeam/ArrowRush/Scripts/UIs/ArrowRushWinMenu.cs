using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushWinMenu : ArrowRushMenuEntity
    {
        public ArrowRushCollectCurrencyHandler coinCollectHandler;
        public GameObject claimx2Button;
        public GameObject claimx1Button;
        public Text m_earnedCoinsText;
        private int _earnedCoins = 0;

        public override void Awake()
        {
            base.Awake();
            coinCollectHandler.SetCallBack(OnCoinAddCallback);
        }

        private void OnCoinAddCallback(float number, uint currencyIndex)
        {
            ArrowRushUserData.AddCoins(number);
        }

        public override void Update()
        {
            base.Update();
        }

        public void ShowWin(int earnedCoins)
        {
            //If player don't get more then 50 coins, just bonus to player for a win
            if (earnedCoins < 50)
                earnedCoins = 50;

            claimx1Button.SetActive(true);
            claimx2Button.SetActive(true);

            _earnedCoins = earnedCoins;
            m_earnedCoinsText.text = string.Format("{0}", earnedCoins);
            Enable(true);
        }

        private void OnEnable()
        {
        }

        //public void SetStars(int stars)
        //{
        //    m_earnedStarText.text = string.Format("+{0}<sprite=3>", stars);
        //}

        public void OnRewarded(int p, bool success)
        {
            if (success)
            {
                CollectCoins(true);
            }
        }

        private void CollectCoins(bool isDouble)
        {
            if (isDouble)
                _earnedCoins *= 2;
            m_earnedCoinsText.text = string.Format("{0}", _earnedCoins);

            claimx2Button.SetActive(isDouble);
            claimx1Button.SetActive(!isDouble);

            Vector3 pos = claimx2Button.transform.position;
            if (!isDouble)
                pos = claimx1Button.transform.position;

            coinCollectHandler.AddObjs(_earnedCoins, pos);

            StartCoroutine(OnCollectCoins());
        }

        private IEnumerator OnCollectCoins()
        {
            while (coinCollectHandler.IsShowing())
                yield return null;

            ArrowRushLevelManager.Load();
        }

        public override void OnButtonClicked(ref Button button)
        {
            if (coinCollectHandler.IsShowing())
                return;

            base.OnButtonClicked(ref button);
            if (string.Compare(button.name, "NextButton") == 0)
            {
                CollectCoins(false);
            }
            // else if (string.Compare(button.name, "WatchAdsButton") == 0)
            // {
            //     if (ArrowRushAdsHandler.I.IsRewardBasedVideoLoaded())
            //     {
            //         ArrowRushAdsHandler.I.ShowVideoAds(0, -1, OnRewarded);
            //     }
            //     else
            //     {
            //         ArrowRushUnavailableButtonBehavior buttonBehavior = button.GetComponent<ArrowRushUnavailableButtonBehavior>();
            //         if (buttonBehavior != null)
            //             buttonBehavior.StartBehaviour();
            //     }
            // }
        }
    }
}