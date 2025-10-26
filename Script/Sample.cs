using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class Sample : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float walkSpeed = 1.3f;
    [SerializeField] private float runSpeed = 3.0f;
    [SerializeField] private float jumpPower = 5.0f; // ジャンプ力

    private Animator animator;
    private CharacterController charController;

    private Vector3 moveVelocity; // 移動速度情報（x,zは移動、yは垂直方向）
    private float gravity = -9.81f; // 重力

    void Start()
    {
        charController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false; // Root Motionを無効化
    }

    void Update()
    {
        // --- 水平方向の入力 ---
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = new Vector3(Camera.main.transform.forward.x, 0, Camera.main.transform.forward.z).normalized;
        Vector3 right = new Vector3(Camera.main.transform.right.x, 0, Camera.main.transform.right.z).normalized;
        Vector3 moveDirection = forward * v + right * h;

        bool isMoving = moveDirection.sqrMagnitude > 0.01f;
        bool isRunning = isMoving && Input.GetKey(KeyCode.LeftShift);

        // --- Animatorに反映 ---
        animator.SetBool("isRunning", isRunning);
        animator.SetFloat("MovingSpeed", isMoving ? 1f : 0f);

        // --- 回転 ---
        if (isMoving)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        // --- 水平方向の速度 ---
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        moveVelocity.x = moveDirection.x * currentSpeed;
        moveVelocity.z = moveDirection.z * currentSpeed;

        // --- ジャンプ処理 ---
        if (charController.isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveVelocity.y = jumpPower;
                //animator.SetTrigger("Jump");
            }
            else
            {
                // 地上にいる場合は少しだけ下向き速度を与えて安定させる
                moveVelocity.y = -0.1f;
            }
        }
        else
        {
            // 空中では重力を加算
            moveVelocity.y += gravity * Time.deltaTime;
        }

        // --- 移動 ---
        charController.Move(moveVelocity * Time.deltaTime);
    }

    public void OnFootstep()
    {
        Debug.Log("Footstep event triggered");
    }
}