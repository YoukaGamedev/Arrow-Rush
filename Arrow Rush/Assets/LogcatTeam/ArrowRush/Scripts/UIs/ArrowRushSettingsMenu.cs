using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushSettingsMenu : ArrowRushMenuEntity
    {
        public GameObject vibrateOffIcon;
        public GameObject soundOffIcon;
        public GameObject musicOffIcon;

        public override void Awake()
        {
            base.Awake();
        }

        private void OnEnable()
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            soundOffIcon.SetActive(!ArrowRushAudioManager.SoundIsOn);
            musicOffIcon.SetActive(!ArrowRushAudioManager.MusicIsOn);
        }

        public override void OnButtonClicked(ref Button button)
        {
            base.OnButtonClicked(ref button);
            if (string.Compare(button.name, "VibrateButton") == 0)
            {
                UpdateStatus();
            }
            else if (string.Compare(button.name, "SoundButton") == 0)
            {
                ArrowRushAudioManager.ToggleSound();
                UpdateStatus();
            }
            else if (string.Compare(button.name, "MusicButton") == 0)
            {
                ArrowRushAudioManager.ToggleMusic();
                UpdateStatus();
            }
            else if (string.Compare(button.name, "ExitButton") == 0)
            {
                Enable(false);
                Show(false);
            }
        }
    }
}