using UnityEngine;
using UnityEngine.UI;
using System;

public class WordDisplayUI : MonoBehaviour
{
    [SerializeField] private Text wordText;
   [SerializeField] private Text GoalwordText;

    private string correctWord;
    private char[] displayChars;
    private int[] revealCount;

    // イベント定義
    public event Action OnWordCompleted;

    void Start()
    {
        AlphabetSpawner spawner = FindObjectOfType<AlphabetSpawner>();
        if (spawner == null || spawner.CurrentWord == null) return;

        correctWord = spawner.CurrentWord.word.ToUpper();
        displayChars = new string('_', correctWord.Length).ToCharArray();
        revealCount = new int[correctWord.Length];

        UpdateDisplay();
    }

    public void RevealLetter(string letter)
    {
        char c = letter.ToUpper()[0];

        for (int i = 0; i < correctWord.Length; i++)
        {
            if (correctWord[i] == c && displayChars[i] == '_')
            {
                displayChars[i] = c;
                revealCount[i]++;
                break; // 一度に1文字だけ開示
            }
        }

        UpdateDisplay();

        // --- ✅ 単語が完成したらイベントを発火 ---
        if (IsWordComplete())
        {
            OnWordCompleted?.Invoke();
            // メッセージ表示 ---
                if (GoalwordText != null)
                {
                    GoalwordText.text = "ゴールが解放された！急いで向かおう！";
                }
        }
    }

    private void UpdateDisplay()
    {
        wordText.text = string.Join(" ", displayChars);
    }

    public bool IsWordComplete()
    {
        foreach (char ch in displayChars)
        {
            if (ch == '_') return false;
        }
        return true;
    }

    public string GetCorrectWord()
    {
        return correctWord;
    }
}
