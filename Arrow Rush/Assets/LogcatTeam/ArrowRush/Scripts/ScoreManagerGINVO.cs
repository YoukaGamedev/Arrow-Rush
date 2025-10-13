using UnityEngine;
using System.Collections;
using System.Runtime.InteropServices;

public class ScoreManagerGINVO : MonoBehaviour
{
    public static ScoreManagerGINVO Instance { get; private set; }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SubmitScore(int score);

    [DllImport("__Internal")]
    private static extern void ShowLeaderboardModal();
#endif

    private float timer = 0f;
    private bool timerRunning = false;

    [Header("Score Settings")]
    public float maxTime = 60f; // Max waktu per level (detik)
    public float scoreExponent = 1.3f; // Skor akan naik dengan level^1.3
    public float timerBonusMultiplier = 0.5f; // Bonus maksimum 50% dari base score

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        StartCoroutine(TimerCoroutine());
    }

    private IEnumerator TimerCoroutine()
    {
        timer = 0f;
        timerRunning = true;

        while (timerRunning)
        {
            yield return new WaitForSeconds(1f); // Tunggu 1 detik
            timer += 1f;
        }
    }

    /// <summary>
    /// Call this when player finishes or fails a level
    /// </summary>
    /// <param name="level">Current level player has reached</param>
    public int CalculateScore(int level)
    {
        timerRunning = false;

        float baseScore = 100f * Mathf.Pow(level, scoreExponent);

        // Semakin cepat, semakin besar bonus (maksimal bonusMultiplier)
        float timeFactor = Mathf.Clamp(maxTime - timer, 0, maxTime) / maxTime;
        float bonusScore = baseScore * (timerBonusMultiplier * timeFactor);

        int finalScore = Mathf.FloorToInt(baseScore + bonusScore);

        return finalScore;
    }

    public void SubmitPlayerScore(int level)
    {
        int score = CalculateScore(level);
#if UNITY_WEBGL && !UNITY_EDITOR
        SubmitScore(score);
#else
        Debug.Log($"SubmitScore called with value: {score} (Editor)");
#endif
    }

    public void ShowLeaderboard()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        ShowLeaderboardModal();
#else
        Debug.Log("ShowLeaderboardModal called (Editor)");
#endif
    }

    public float GetCurrentTimer()
    {
        return timer;
    }

    public void ResetTimer()
    {
        timer = 0f;
    }
}