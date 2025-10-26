using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ItemCollector の収集状況を監視して
/// ItemMessageUI にメッセージを表示するスクリプト
/// 正解文字セットに基づいて「全部集めたか」を判定
/// </summary>
public class ItemMessageWatcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ItemCollector itemCollector; // ItemCollector をアサイン
    [SerializeField] private ItemMessageUI itemMessageUI; // ItemMessageUI をアサイン

    [Header("Correct Letters (大文字)")]
    [SerializeField] private string correctWord = "EXAMPLE"; 
    // AlphabetSpawnerで選ばれた単語を大文字でセット

    private HashSet<char> correctLetters = new HashSet<char>();
    private HashSet<char> collectedLetters = new HashSet<char>();
    private HashSet<char> previousCollectedLetters = new HashSet<char>();

    private void Start()
    {
        // 正解文字セットを作成
        correctLetters = new HashSet<char>(correctWord.ToUpper().ToCharArray());

        // 初期状態の収集文字
        foreach (string s in itemCollector.GetCollectedItems())
        {
            if (!string.IsNullOrEmpty(s))
                previousCollectedLetters.Add(s[0]);
        }
    }

    private void Update()
    {
        if (itemCollector == null || itemMessageUI == null) return;

        collectedLetters.Clear();
        foreach (string s in itemCollector.GetCollectedItems())
        {
            if (!string.IsNullOrEmpty(s))
                collectedLetters.Add(s[0]);
        }

        // 新しく取得した文字を検出
        foreach (char c in collectedLetters)
        {
            if (!previousCollectedLetters.Contains(c))
            {
                itemMessageUI.ShowGetMessage(c);
            }
        }

        // 全部集めたか判定
        if (!previousCollectedLetters.IsSupersetOf(correctLetters) &&
             collectedLetters.IsSupersetOf(correctLetters))
        {
            itemMessageUI.ShowAllCollectedMessage();
        }

        // 更新
        previousCollectedLetters = new HashSet<char>(collectedLetters);
    }
}
