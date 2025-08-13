using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushUserData
    {
        #region Level
        private static int _lastLevel = -1;
        private static int currLevel = -1;
        const string LAST_LEVEL = "last_level";
        public static int GetLastLevel()
        {
            if (_lastLevel == -1)
                _lastLevel = PlayerPrefs.GetInt(LAST_LEVEL, 0);

            if (currLevel == -1)
                currLevel = _lastLevel;

            return _lastLevel;
        }

        public static void SetLastLevel(int lvl)
        {
            _lastLevel = lvl;
            PlayerPrefs.SetInt(LAST_LEVEL, lvl);
        }

        public static void NextLevel()
        {
            SetLastLevel(GetLastLevel() + 1);
        }

        public static int GetCurrLevel()
        {
            if (currLevel == -1)
                currLevel = GetLastLevel();

            return currLevel;
        }
        public static void UpdateCurrLevel()
        {
            currLevel = GetLastLevel();
        }

        #endregion Level

        const string COIN_NUMBER = "coin_number";
        private static float _coins = -1;
        public static float GetCoins()
        {
            if (_coins == -1)
                _coins = PlayerPrefs.GetFloat(COIN_NUMBER, 50.0f);
            return _coins;
        }

        public static void AddCoins(float add) { SetCoins(GetCoins() + add); }
        public static void RemoveCoins(float remove) { SetCoins(GetCoins() - remove); }

        private static void SetCoins(float coins)
        {
            if (coins < 0)
                coins = 0;
            _coins = coins;
            PlayerPrefs.SetFloat(COIN_NUMBER, coins);
        }
    }
}