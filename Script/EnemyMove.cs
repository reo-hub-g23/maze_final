using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMove : MonoBehaviour
{
    [Header("追跡対象")]
    [SerializeField] private Transform player; // 追跡するプレイヤーのTransform

    [Header("追跡設定")]
    [SerializeField] private float chaseRange = 10f;   // 追跡開始距離
    [SerializeField] private float stopDistance = 2f;  // プレイヤーに近づきすぎたら停止する距離

    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (player == null)
        {
            // プレイヤー未設定なら検索
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
            else
                return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseRange && distance > stopDistance)
        {
            // プレイヤーが範囲内 → 追跡開始
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else if (distance <= stopDistance)
        {
            // 近づきすぎたら停止（攻撃待機など）
            agent.isStopped = true;
        }
        else
        {
            // 範囲外 → 停止または巡回状態など
            agent.isStopped = true;
        }
    }
}
