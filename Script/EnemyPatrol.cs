using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform[] patrolPoints;   // 巡回するポイント
    public float moveSpeed = 2f;       // 移動速度
    public float reachDistance = 0.1f; // 到達判定

    private int currentPointIndex = 0;

    void Update()
    {
        if (patrolPoints.Length == 0) return;

        Transform target = patrolPoints[currentPointIndex];
        Vector3 direction = (target.position - transform.position).normalized;

        // 移動
        transform.position += direction * moveSpeed * Time.deltaTime;

        // 方向を向く
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direction);

        // 到達判定
        if (Vector3.Distance(transform.position, target.position) < reachDistance)
        {
            // 次のポイントへ
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }
    }
}
