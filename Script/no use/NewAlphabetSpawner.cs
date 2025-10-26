using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class NewAlphabetSpawner : MonoBehaviour
{
    [Header("基本設定")]
    public GameObject alphabetPrefab;   // アルファベットPrefab
    public WordManager wordManager;     // 単語管理

    [Header("スポーンポイント設定")]
    public Transform[] correctSpawnPoints; // 正解用のスポーンポイント（Inspectorで指定）
    public Transform[] wrongSpawnPoints;   // 不正解用のスポーンポイント（Inspectorで指定）

    private WordData currentWord;

    void Start()
    {
        // ランダムな単語を取得
        currentWord = wordManager.GetRandomWord();
        if (currentWord == null) return;

        Debug.Log("選ばれた単語: " + currentWord.word);

        // 日本語をUIに表示
        WordPanelController panel = FindObjectOfType<WordPanelController>();
        if (panel != null)
        {
            panel.ShowMeaningForWord(currentWord.word);
        }

        // アルファベットを配置
        SpawnWord(currentWord.word);
    }

    void SpawnWord(string word)
    {
        List<char> correctChars = new List<char>(word.ToUpper().ToCharArray());

        // --- スポーンポイントをシャッフル ---
        List<Transform> correctPoints = new List<Transform>(correctSpawnPoints);
        List<Transform> wrongPoints = new List<Transform>(wrongSpawnPoints);
        Shuffle(correctPoints);
        Shuffle(wrongPoints);

        // --- 正解文字をスポーン ---
        for (int i = 0; i < correctPoints.Count && i < correctChars.Count; i++)
        {
            SpawnAlphabetItem(correctChars[i], correctPoints[i].position);
        }

        // --- 不正解文字を準備 ---
        string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        List<char> wrongCandidates = new List<char>(alphabet.ToCharArray());

        // 正解に含まれる文字を除外
        foreach (char c in correctChars)
        {
            wrongCandidates.Remove(c);
        }

        // --- 不正解文字をスポーン ---
        for (int i = 0; i < wrongPoints.Count; i++)
        {
            char wrongChar = wrongCandidates[Random.Range(0, wrongCandidates.Count)];
            SpawnAlphabetItem(wrongChar, wrongPoints[i].position);
        }
    }

    void SpawnAlphabetItem(char c, Vector3 pos)
    {
        GameObject obj = Instantiate(alphabetPrefab, pos, Quaternion.identity);

        // Prefab内の TextMeshPro に文字を設定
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

    // --- シャッフル処理 ---
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }
}
