using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushLevelManager : MonoBehaviour
    {
        public static ArrowRushLevelManager I = null;
        public ArrowRushLevelEntity levelEntity;
        // public ArrowRushMoneyReward coinRewardPrefab;

        [SerializeField] private ArrowRushCombineEffect _winEffect;
        private ArrowRushHomeMenu _homeUI;
        private ArrowRushHudMenu _hudUI;
        private bool _isGameStarted = false;
        private bool _isGameReady = false;
        private bool _isGameFinished = false;
        private float _stateTimer = 0.0f;
        // private int _collectedCoins = 0;

        // Increase speed for finishing state
        public static float SpeedFactor
        {
            get
            {
                if (I == null || !I.IsGameFinished())
                    return 1.0f;
                return 2.0f;
            }
        }

        private void Awake()
        {
            I = this;
            //ArrowRushUserData.UpdateCurrLevel();
        }

        private void Start()
        {
            ArrowRushMenuHandler.I.HideAllMenus();

            _homeUI = ArrowRushMenuHandler.I.GetMenu<ArrowRushHomeMenu>();
            _hudUI = ArrowRushMenuHandler.I.GetMenu<ArrowRushHudMenu>();

            levelEntity.SetUp(this);
        }

        private void Update()
        {
            _stateTimer += Time.deltaTime;

            if (!IsGameReady())
            {
                if (_stateTimer >= 1.25f)
                    OnGameReady();
            }
            else if (!_isGameStarted)
            {
            }
            else
            {
                if (!_isGameFinished)
                {
                    if (levelEntity.goalHandler.IsFinished() || _hudUI.movesHandler.IsOutOfMoves())
                    {
                        GameFinish(false);
                    }
                }
            }
        }

        public bool IsGameReady() { return _isGameReady; }
        public bool IsGameStarted() { return _isGameStarted; }
        public bool IsGameFinished() { return _isGameFinished; }

        private void OnGameReady()
        {
            if (_isGameReady)
                return;

            _isGameReady = true;
            _stateTimer = 0.0f;
            //_hudUI.Enable(true);
            // _homeUI.Enable(true);
            // _collectedCoins = 0;
            // _hudUI.collectedCoinsText.text = _collectedCoins.ToString();
        }

        public void OnAddMoreMoves(int moves)
        {
            _hudUI.movesHandler.AddMoves(moves);
            _isGameFinished = false;
            _stateTimer = 0.0f;

            _hudUI.Enable(true);
        }

        public void OnGameStart()
        {
            if (_isGameStarted)
                return;

            _isGameStarted = true;
            _homeUI.Enable(false);
            _hudUI.Enable(true);
        }

        public void GameFinish(bool isSkip)
        {
            if (_isGameFinished)
                return;
            _isGameFinished = true;
            StartCoroutine(OnGameFinished(isSkip));
        }

        private IEnumerator OnGameFinished(bool isSkip)
        {
            while (levelEntity.goalHandler.Archery.IsShooting())
                yield return null;
            bool isWin = levelEntity.goalHandler.IsFinished() || isSkip;

            _hudUI.Enable(false);
            _isGameFinished = true;
            if (isWin)
                ArrowRushUserData.NextLevel();

            while (levelEntity.goalHandler.Archery.IsShooting() || levelEntity.goalHandler.SlotHandler.HaveArrow())
                yield return null;

            if (isWin)
            {
                _winEffect.Play();

                yield return new WaitForSeconds(1.15f);

                if (!ArrowRushRateInAppReview.IsRated())
                {
                    if (ArrowRushUserData.GetLastLevel() >= 3)
                    {
                        ArrowRushRateInAppReview.I.ShowReview();
                    }
                }

                // ArrowRushShowingIAdMenu.ShowAd("EndGame", false);
                // // while (ArrowRushShowingIAdMenu.I.IsEnabled())
                //      yield return null;

                ArrowRushMenuHandler.I.GetMenu<ArrowRushWinMenu>();
            }
            else
            {
                ArrowRushMenuHandler.I.GotoMenu(typeof(ArrowRushGetMoreMovesMenu));
            }

            ArrowRushUserData.UpdateCurrLevel();
            ScoreManagerGINVO.Instance.SubmitPlayerScore(ArrowRushUserData.GetCurrLevel());
        }

        public ArrowRushHudMenu GetHud() { return _hudUI; }
        // public int GetCoinsCollected() { return _collectedCoins; }

        public bool CanClick()
        {
            return IsGameStarted() && !_hudUI.movesHandler.IsOutOfMoves() && !IsGameFinished();
        }

        // public void AddCoins(int coins, Vector3 wp, Vector3 randomOffsetPos)
        // {
        //     if (coins <= 0)
        //         return;

        //     for (int q = 0; q < coins; q++)
        //     {
        //         ArrowRushMoneyReward r = Instantiate<ArrowRushMoneyReward>(coinRewardPrefab);
        //         r.Add(wp + randomOffsetPos * Random.value);
        //     }

        //     _collectedCoins += coins;
        //     // _hudUI.collectedCoinsText.text = _collectedCoins.ToString();
        // }

        private void OnDestroy()
        {
            if (I == this)
                I = null;
        }

        public static void Load()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}