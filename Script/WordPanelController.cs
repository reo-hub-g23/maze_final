using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class WordPanelController : MonoBehaviour
{
    public Text outputText;           // 日本語を表示するUI
    public RowTexts[] rows;           // 単語帳パネル内のRowを登録

    [System.Serializable]
    public class RowTexts
    {
        public Text textEN; // 英単語 (例: APPLE)
        public Text textJP; // 日本語 (例: りんご)
    }

    private Dictionary<string, string> wordDictionary = new Dictionary<string, string>();

    void Start()
    {
        // Rowごとに英単語と日本語を辞書に登録
        for (int i = 0; i < rows.Length; i++)
        {
            if (rows[i].textEN != null && rows[i].textJP != null)
            {
                string en = rows[i].textEN.text.Trim().ToLower();
                string jp = rows[i].textJP.text.Trim();

                if (!wordDictionary.ContainsKey(en))
                {
                    wordDictionary.Add(en, jp);
                }
            }
        }
    }

    //AlphabetSpawnerから呼ばれる：英単語を受け取って日本語を出す
    public void ShowMeaningForWord(string englishWord)
    {
        if (string.IsNullOrEmpty(englishWord)) return;

        string key = englishWord.Trim().ToLower();
        if (wordDictionary.TryGetValue(key, out string jp))
        {
            outputText.text = jp;
        }
        else
        {
            outputText.text = "（対応なし）";
        }
    }
}
