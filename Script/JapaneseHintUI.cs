using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class JapaneseHintUI : MonoBehaviour
{
    [Header("参照するマネージャー")]
    public WordManager wordManager;  // ランダム単語を選んでいるWordManager

    [Header("UI参照")]
    public Text hintText;            // ゲーム中に表示する日本語UI Text

    [Header("単語帳パネルの親オブジェクト")]
    public Transform wordPanelParent; // 単語帳パネルの親（行の親オブジェクト）

    // 内部辞書：英単語→日本語
    private Dictionary<string, string> wordDictionary = new Dictionary<string, string>();

    void Start()
    {
        BuildWordDictionary();
        ShowJapaneseHint();
    }

    // --- 単語帳のUIから英語-日本語ペアを自動登録 ---
    void BuildWordDictionary()
    {
        wordDictionary.Clear();

        // 子オブジェクトを走査
        foreach (Transform child in wordPanelParent)
        {
            Text[] texts = child.GetComponentsInChildren<Text>();
            if (texts.Length >= 2)
            {
                string jp = texts[0].text.Trim(); // 左列の日本語
                string en = texts[1].text.Trim().ToUpper(); // 右列の英語
                if (!wordDictionary.ContainsKey(en))
                    wordDictionary.Add(en, jp);
            }
        }

        Debug.Log($"登録された単語数: {wordDictionary.Count}");
    }

    // --- 選ばれた英単語に対応する日本語を表示 ---
    public void ShowJapaneseHint()
    {
        if (wordManager == null || hintText == null)
            return;

        var selected = wordManager.GetRandomWord();
        if (selected == null)
            return;

        string selectedWord = selected.word.Trim().ToUpper();

        if (wordDictionary.TryGetValue(selectedWord, out string jp))
        {
            hintText.text = jp;
            Debug.Log($"英単語 {selectedWord} → 日本語 {jp}");
        }
        else
        {
            hintText.text = "（対応なし）";
            Debug.LogWarning($"日本語訳が見つかりません: {selectedWord}");
        }
    }
}
