using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ItemMessageUI : MonoBehaviour
{
    [SerializeField] private Text messageText;          // メッセージ表示用テキスト
    [SerializeField] private float messageDuration = 2f; // 表示時間（秒）

    private Coroutine currentMessageCoroutine;

    /// <summary>
    /// 文字を取得したときのメッセージを表示
    /// </summary>
    public void ShowGetMessage(char letter)
    {
        string message = $"アルファベット{letter}をゲット！";
        ShowMessage(message);
    }

    
    /// 必要なアルファベットをすべて集めたときのメッセージを表示
    
    public void ShowAllCollectedMessage() //使わない
    {
        string message = "必要なアルファベットを全部集めたね！ゴールに行こう！";
        ShowMessage(message);
    }

    /// <summary>
    /// 汎用メッセージ表示処理
    /// </summary>
    public void ShowMessage(string message)
    {
        if (currentMessageCoroutine != null)
            StopCoroutine(currentMessageCoroutine);

        currentMessageCoroutine = StartCoroutine(ShowMessageCoroutine(message));
    }

    private IEnumerator ShowMessageCoroutine(string message)
    {
        messageText.text = message;
        messageText.enabled = true;
        yield return new WaitForSeconds(messageDuration);
        messageText.enabled = false;
    }
}
