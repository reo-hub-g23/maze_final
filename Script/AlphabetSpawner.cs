using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class AlphabetSpawner : MonoBehaviour
{
    [Header("Prefab & 管理")]
    public GameObject alphabetPrefab;   // アルファベットPrefab
    public WordManager wordManager;     // 単語管理

    [Header("スポーン位置設定")]
    public Transform[] correctSpawnPoints; // 正しい文字用スポーンポイント（例：6個）
    public Transform[] wrongSpawnPoints;   // 間違った文字用スポーンポイント（例：5個）

    public WordData CurrentWord => currentWord; // ← 他スクリプトから取得できるように追加

    private WordData currentWord;

    void Start()
    {
        // ランダムな単語を取得
        currentWord = wordManager.GetRandomWord();
        if (currentWord == null) return;

        Debug.Log("選ばれた単語: " + currentWord.word + "文字数: " + currentWord.word.Length);



        // 日本語をUIに表示
        WordPanelController panel = FindObjectOfType<WordPanelController>();
        if (panel != null)
        {
            panel.ShowMeaningForWord(currentWord.word);
        }

        // アルファベットをスポーン
        SpawnWord(currentWord.word);
    }

    void SpawnWord(string word)
    {
        // --- 正解文字 ---
        List<char> correctChars = new List<char>(word.ToUpper().ToCharArray());
        Shuffle(correctChars); // 並び順を変えたい場合（ランダム配置用）

        // --- 不正解文字 ---
        string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        List<char> wrongCandidates = new List<char>(alphabet.ToCharArray());
        foreach (char c in correctChars)
        {
            wrongCandidates.Remove(c); // 正解文字は除外
        }
        Shuffle(wrongCandidates); // シャッフル
        List<char> wrongChars = wrongCandidates.GetRange(0, Mathf.Min(5, wrongCandidates.Count)); // 最大5文字

        // --- スポーンポイントをシャッフル ---
        List<Transform> correctPoints = new List<Transform>(correctSpawnPoints);
        List<Transform> wrongPoints = new List<Transform>(wrongSpawnPoints);
        Shuffle(correctPoints);
        Shuffle(wrongPoints);

        // --- 正しい文字を配置 ---
        for (int i = 0; i < correctPoints.Count && i < correctChars.Count; i++)
        {
            SpawnAlphabetItem(correctChars[i], correctPoints[i].position);
        }

        // --- 間違った文字を配置 ---
        for (int i = 0; i < wrongPoints.Count && i < wrongChars.Count; i++)
        {
            SpawnAlphabetItem(wrongChars[i], wrongPoints[i].position);
        }
    }

    void SpawnAlphabetItem(char c, Vector3 pos)
    {
        GameObject obj = Instantiate(alphabetPrefab, pos, Quaternion.identity);

        // TextMeshProに文字設定
        TextMeshPro tmp = obj.GetComponentInChildren<TextMeshPro>();
        if (tmp != null)
        {
            tmp.text = c.ToString();
        }

        // AlphabetItem に情報を渡す
        AlphabetItem item = obj.GetComponent<AlphabetItem>();
        if (item != null)
        {
            item.letter = c.ToString();
        }
    }

    // --- シャッフル関数 ---
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }
}
