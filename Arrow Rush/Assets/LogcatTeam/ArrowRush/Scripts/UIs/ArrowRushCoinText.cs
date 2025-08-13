using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushCoinText : MonoBehaviour
    {
        public Text coinText;
        private float m_coins = -1;
        private float m_deltaCoins;
        private float m_targetCoins = -1;

        private void OnEnable()
        {
            ResetMe();
        }

        private void Update()
        {
            if (m_targetCoins != GetCoins())
            {
                m_targetCoins = GetCoins();
                m_deltaCoins = (float)(m_targetCoins - m_coins) / 0.175f;
                if (m_deltaCoins < 0.0f)
                {
                    ResetMe();
                }
            }

            if (m_targetCoins != m_coins)
            {
                m_coins += m_deltaCoins * Time.deltaTime;
                if (m_deltaCoins < 0.0f)
                {
                    if (m_coins < m_targetCoins)
                        m_coins = m_targetCoins;
                }
                else
                {
                    if (m_coins > m_targetCoins)
                        m_coins = m_targetCoins;
                }
                UpdateText();
            }
        }

        public void ResetMe()
        {
            m_targetCoins = GetCoins();
            m_coins = m_targetCoins;
            UpdateText();
        }

        private void UpdateText()
        {
            coinText.text = ((int)m_coins).ToString();
        }

        private float GetCoins()
        {
            return ArrowRushUserData.GetCoins();
        }
    }
}