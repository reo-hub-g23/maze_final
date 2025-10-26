using UnityEngine;

public class GoalUnlocker : MonoBehaviour
{
    [SerializeField] private GameObject goalBlocker; // ゴールを塞ぐオブジェクト

    private void Start()
    {
        WordDisplayUI wordDisplay = FindObjectOfType<WordDisplayUI>();
        if (wordDisplay != null)
        {
            wordDisplay.OnWordCompleted += UnlockGoal;
        }
        else
        {
            Debug.LogWarning("WordDisplayUI が見つかりません");
        }
    }

    private void UnlockGoal()
    {
        if (goalBlocker != null)
        {
            goalBlocker.SetActive(false);
            Debug.Log("ゴールが解放されました！");
        }
    }

    private void OnDestroy()
    {
        // イベント登録を解除しておく（安全対策）
        WordDisplayUI wordDisplay = FindObjectOfType<WordDisplayUI>();
        if (wordDisplay != null)
        {
            wordDisplay.OnWordCompleted -= UnlockGoal;
        }
    }
}
