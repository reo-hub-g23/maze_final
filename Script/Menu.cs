using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject wordPanel;       // パネル本体
    [SerializeField] private Button closeWordButton;     // パネルの閉じるボタン

    [SerializeField] private GameObject ItemPanel;       // itemパネル本体
    [SerializeField] private Button closeItemButton;     // itemパネルの閉じるボタン
    [SerializeField] private Button showItemButton;      // itemパネルを開くボタン

    [SerializeField] private float wordPanelDisplayTime = 10f; // WordPanel の自動閉じ時間

    private bool isPaused = false;  // 一時停止中かどうか
    private bool wordPanelTimerStarted = false; // 10秒タイマー開始済みか

    private void Start()
    {
        if (closeWordButton != null)
            closeWordButton.onClick.AddListener(CloseWordPanel);

        if (closeItemButton != null)
            closeItemButton.onClick.AddListener(CloseItemPanel);

        if (showItemButton != null)
            showItemButton.onClick.AddListener(ShowItemPanel);

        ItemPanel.SetActive(false);

        // WordPanel が最初から表示されていたら停止＆自動で10秒後に閉じる
        if (wordPanel != null && wordPanel.activeSelf)
        {
            PauseGame();
            StartCoroutine(AutoCloseWordPanel());
            wordPanelTimerStarted = true;
        }
    }

    private void Update()
    {
        // WordPanel が後から表示された場合（再表示された時も含む）
        if (wordPanel != null && wordPanel.activeSelf && !wordPanelTimerStarted)
        {
            PauseGame();
            StartCoroutine(AutoCloseWordPanel());
            wordPanelTimerStarted = true;
        }
    }

    private IEnumerator AutoCloseWordPanel()
    {
        yield return new WaitForSecondsRealtime(wordPanelDisplayTime); // ポーズ中でも時間進む
        CloseWordPanel();
    }

    private void CloseWordPanel()
    {
        if (wordPanel != null)
            wordPanel.SetActive(false);

        ResumeGame();
        wordPanelTimerStarted = false;
    }

    private void CloseItemPanel()
    {
        if (ItemPanel != null)
            ItemPanel.SetActive(false);

        ResumeGame();
    }

    private void ShowItemPanel()
    {
        if (ItemPanel != null)
            ItemPanel.SetActive(true);

        PauseGame();
    }

    private void PauseGame()
    {
        if (!isPaused)
        {
            Time.timeScale = 0f;
            isPaused = true;
        }
    }

    private void ResumeGame()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
        }
    }
}
