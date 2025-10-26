using UnityEngine;
using UnityEngine.UI;
using System;

public class GoalResult : MonoBehaviour
{
    [SerializeField] private Text clearTimeText;

    private void Start()
    {
        // GameData からクリアタイムを取得
        float clearTime = GameData.ClearTime;

        // 分:秒 形式に変換
        TimeSpan span = TimeSpan.FromSeconds(clearTime);
        clearTimeText.text = span.ToString(@"mm\:ss");
    }
}
