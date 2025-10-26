using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;     // スコア表示用 Text
    private int currentScore = 0;

    // スコアを追加
    public void AddScore(int amount)
    {
        currentScore += amount;
        if (currentScore < 0) currentScore = 0;
        UpdateScoreUI();
    }

    // 現在スコアを取得
    public int GetScore()
    {
        return currentScore;
    }

    // スコアリセット
    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    // UI更新
    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore}";
        else
            Debug.LogWarning("Score Text が未設定です");
    }
}
