using UnityEngine;
using UnityEngine.UI;

public class WordManager : MonoBehaviour
{
    public Text[] wordTexts; // UIに置いた英単語のText
    private WordData[] words;

    private void Awake()
    {
        words = new WordData[wordTexts.Length];

        for (int i = 0; i < wordTexts.Length; i++)
        {
            if (wordTexts[i] != null)
            {
                string line = wordTexts[i].text; // 例: "DOG"
                words[i] = new WordData
                {
                    word = line.Trim(),
                    meaning = "" // 今は空
                };
            }
        }
    }

    public WordData GetRandomWord()
    {
        if (words == null || words.Length == 0) return null;
        return words[Random.Range(0, words.Length)];
    }
}