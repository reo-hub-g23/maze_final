using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

[RequireComponent(typeof(CharacterController))]
public class PlayerStatus : MonoBehaviour
{
    [Header("プレイヤーHP設定")]
    public int maxHP = 100;
    public int currentHP;

    [Header("UI")]
    public Slider hpSlider; // シーンに配置した Slider を割り当て

    [Header("死亡後の遷移設定")]
    public string gameOverSceneName = "GameOverScene"; 

    private void Start()
    {
        currentHP = maxHP;

        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }

    // ダメージ処理
    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (hpSlider != null)
        {
            hpSlider.value = currentHP;
        }

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("プレイヤー死亡！");
         SceneManager.LoadScene(gameOverSceneName);
    }
}
