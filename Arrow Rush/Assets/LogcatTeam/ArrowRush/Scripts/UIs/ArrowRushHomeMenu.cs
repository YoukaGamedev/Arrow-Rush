using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushHomeMenu : ArrowRushMenuEntity
    {
        public override void Awake()
        {
            base.Awake();
        }

        // private void Start()
        // {
        //     _helper.AddMenu(ArrowRushMenuHandler.I.GetMenu(typeof(ArrowRushSignMenu)));
        // }

        public override void Update()
        {
            base.Update();
        }

        private void OnEnable()
        {
            UpdateStatus();
        }

        // public override void Enable(bool bEnable)
        // {
        //     base.Enable(bEnable);

        //     if (bEnable)
        //     {
        //         if (ArrowRushSignMenu.ShouldShowDailyReward())
        //         {
        //             ArrowRushMenuHandler.I.GetMenu(typeof(ArrowRushSignMenu)).Enable(true);
        //         }
        //     }
        // }

        private void UpdateStatus()
        {
        }

        public override void OnButtonClicked(ref Button button)
        {
            if (ShouldHide())
                return;

            if (string.Compare(button.name, "SettingsButton") == 0)
            {
                ArrowRushMenuHandler.I.GetMenu<ArrowRushSettingsMenu>().Enable(true);
            }
            else if (string.Compare(button.name, "PlayButton") == 0)
            {
                if (ArrowRushLevelManager.I != null)
                {
                    ArrowRushLevelManager.I.OnGameStart();
                    Enable(false);
                }
            }
        }
    }
}