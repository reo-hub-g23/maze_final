using System;
using UnityEngine;
using UnityEngine.UI;

public class TimeCounter : MonoBehaviour
{
    [SerializeField] private Text timeText;          // 時間表示用テキスト
    [SerializeField] private GameObject wordPanel;   // カウント開始条件のパネル

    private float elapsedSeconds = 0f;   // 経過時間
    private bool isCounting = false;     // カウント中かどうか
    private bool hasStarted = false;     // 一度だけカウント開始するためのフラグ

    void Start()
    {
        timeText.text = "00:00"; 
        timeText.color = Color.white;

        // 起動時にパネルが表示されていたらゲームを一時停止
        if (wordPanel != null && wordPanel.activeSelf)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
            isCounting = true;
            hasStarted = true;
        }
    }

    void Update()
    {
        // wordPanel が閉じた瞬間にカウント開始 & ゲーム再開
        if (!hasStarted && wordPanel != null && !wordPanel.activeSelf)
        {
            Time.timeScale = 1f;   // 再開！
            isCounting = true;
            hasStarted = true;
        }

        // カウント中のみ時間を加算
        if (isCounting)
        {
            elapsedSeconds += Time.deltaTime;

            int minutes = (int)(elapsedSeconds / 60);
            int seconds = (int)(elapsedSeconds % 60);
            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}
