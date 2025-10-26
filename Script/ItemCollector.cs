using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemCollector : MonoBehaviour
{
    [Header("UI References")]
    public Transform itemPanel;           // ボタンを並べる親
    public GameObject letterButtonPrefab; // 文字ボタンPrefab
    public Button deleteButton;           // 削除ボタン

    [Header("Settings")]
    public int maxItems = 20;             // 最大所持数

    [Header("Sound")]
    public AudioSource audioSource;   // 再生用 AudioSource

    private List<string> collectedItems = new List<string>();
    private List<GameObject> buttons = new List<GameObject>();
    private GameObject selectedButton;    // 選択中のボタン

    private void Start()
    {
        if (deleteButton != null)
            deleteButton.onClick.AddListener(DeleteSelectedLetter);
        else
            Debug.LogWarning("DeleteButton が未設定です！");
    }

    // --- アイテムに触れた時 ---
    private void OnTriggerEnter(Collider other)
    {
        AlphabetItem alphabetItem = other.GetComponent<AlphabetItem>();
        if (alphabetItem != null && collectedItems.Count < maxItems)
        {
            AddLetter(alphabetItem.letter); // 文字追加 + ボタン生成

            // 追加
            WordDisplayUI display = FindObjectOfType<WordDisplayUI>();
            if (display != null){
            display.RevealLetter(alphabetItem.letter);
            }

            // 音を再生（AudioSource に設定済みのクリップを再生）
            if (audioSource != null){
            audioSource.Play(); // AudioSource にセットした音が流れる
            }
            
            Destroy(other.gameObject);       // アイテム消す
        }
    }

    // --- アイテム追加とボタン生成 ---
    public void AddLetter(string letter)
    {
        collectedItems.Add(letter);
        CreateLetterButton(letter);
    }

    // --- 文字ボタンを生成 ---
    private void CreateLetterButton(string letter)
    {
        GameObject btnObj = Instantiate(letterButtonPrefab, itemPanel);
        btnObj.transform.localScale = Vector3.one;

        // UI Text コンポーネント取得
        Text btnText = btnObj.GetComponentInChildren<Text>();
        if (btnText != null)
        {
            btnText.text = letter;
        }
        else
        {
            Debug.LogError("Prefab 内に Text コンポーネントが見つかりません");
        }

        // ボタンクリックで選択
        Button btn = btnObj.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(() => SelectLetter(btnObj));
        }

        buttons.Add(btnObj);
    }

    // --- ボタン選択 ---
    private void SelectLetter(GameObject btnObj)
    {
        // 前回選択解除
        if (selectedButton != null)
        {
            Image prevImg = selectedButton.GetComponent<Image>();
            if (prevImg != null)
                prevImg.color = Color.white;
        }

        selectedButton = btnObj;

        // 選択中を黄色表示
        Image img = selectedButton.GetComponent<Image>();
        if (img != null)
            img.color = Color.yellow;
    }

    // --- 削除ボタン押下 ---
    private void DeleteSelectedLetter()
    {
        if (selectedButton == null)
        {
            Debug.LogWarning("削除対象のボタンが選択されていません");
            return;
        }

        Text textComp = selectedButton.GetComponentInChildren<Text>();
        if (textComp != null)
        {
            string letter = textComp.text;
            collectedItems.Remove(letter);
            buttons.Remove(selectedButton);
            Destroy(selectedButton);
        }
        else
        {
            Debug.LogWarning("選択中のボタンに Text コンポーネントが見つかりません");
        }

        selectedButton = null;
    }

    // --- 現在の収集アイテム一覧を取得 ---
    public List<string> GetCollectedItems()
    {
        return new List<string>(collectedItems);
    }
}
