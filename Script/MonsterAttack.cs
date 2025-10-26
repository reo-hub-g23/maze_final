using UnityEngine;

public class MonsterAttack : MonoBehaviour
{
    [Header("攻撃設定")]
    public int damage = 10; // 与えるダメージ

    [Header("音設定")]
    public AudioSource audioSource; // 攻撃音をセットする AudioSource

    // isTriggerがONのCollider同士で呼ばれる
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStatus playerStatus = other.GetComponent<PlayerStatus>();
            if (playerStatus != null)
            {
                playerStatus.TakeDamage(damage);
                Debug.Log("プレイヤーに " + damage + " ダメージ！");
            }
             // 攻撃音を再生
                if (audioSource != null)
                {
                    audioSource.Play(); // AudioSource に設定した音を再生
                }
        }
    }
}
