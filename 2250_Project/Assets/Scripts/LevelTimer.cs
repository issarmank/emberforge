using TMPro;
using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    private float timer = 0f;
    private bool isTiming = true;

    public int finalStarCount = 0;

    [Header("Star Thresholds (in seconds)")]
    public float threeStarTime = 60f;
    public float twoStarTime = 120f;
    public float oneStarTime = 180f;

    void Update()
    {
        if (!isTiming) return;

        timer += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
    }

    public void StopTimer()
    {
        isTiming = false;
        CalculateStars();
    }

    public void CalculateStars()
    {
        if (timer <= threeStarTime)
            finalStarCount = 3;
        else if (timer <= twoStarTime)
            finalStarCount = 2;
        else if (timer <= oneStarTime)
            finalStarCount = 1;
        else
            finalStarCount = 0;

        Debug.Log($"🏁 Level complete in {timer:F1} seconds — Awarded {finalStarCount} stars!");
    }

    public float GetTimeTaken() => timer;
    public int GetStarsEarned() => finalStarCount;
}

