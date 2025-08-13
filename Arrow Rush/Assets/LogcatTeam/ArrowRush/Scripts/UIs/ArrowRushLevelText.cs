using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushLevelText : MonoBehaviour
    {
        public Text levelText;

        private void OnEnable()
        {
            UpdateLevelText();
        }

        public void UpdateLevelText()
        {
            levelText.text = string.Format("Level {0}", ArrowRushUserData.GetCurrLevel() + 1);
        }
    }
}