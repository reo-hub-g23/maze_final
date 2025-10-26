using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    [Header("遷移先のシーン名")]
    public string nextSceneName = "GoalScene"; // ←移動したいシーン名をInspectorで指定

    private float elapsedTime = 0f;
    private bool isGoal = false;

    private void Update()
    {
        elapsedTime += Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isGoal) return; // 二重判定防止
        if (!other.CompareTag("Player")) return;

        Debug.Log("ゴール到達！");
        isGoal = true;

        // 経過時間を保存（GameData.ClearTime が定義されている場合）
        GameData.ClearTime = elapsedTime;


        // 少し間を置いて移動（例：1秒後）
        Invoke(nameof(LoadNextScene), 1f);
    }

    private void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log("Goalシーンへ移動: " + nextSceneName);
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("次のシーン名が設定されていません！");
        }
    }
}
