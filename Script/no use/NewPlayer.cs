using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class NewPlayer : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float walkSpeed = 1.3f;
    [SerializeField] private float runSpeed = 3.0f;


    private Animator animator;
    private CharacterController charController;
   

    void Start()
    {
        charController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update(){
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = new Vector3(Camera.main.transform.forward.x, 0, Camera.main.transform.forward.z).normalized;
        Vector3 right = new Vector3(Camera.main.transform.right.x, 0, Camera.main.transform.right.z).normalized;
        Vector3 moveDirection = forward * v + right * h;

        bool isMoving = moveDirection.magnitude > 0.1f;

       
        bool isRunning =  isMoving && Input.GetKey(KeyCode.LeftShift); 

        // Animator 反映
        animator.SetBool("isRunning", isRunning);
        animator.SetFloat("MovingSpeed", isMoving ? 1f : 0f);

        // 実際の移動
        if (isMoving) transform.rotation = Quaternion.LookRotation(moveDirection);
        moveDirection.y += Physics.gravity.y;

     float currentSpeed;
     if (isRunning){
     currentSpeed = runSpeed;
     }else{
     currentSpeed = walkSpeed;
     }
     charController.Move(currentSpeed * Time.deltaTime * moveDirection);
    }

    private void RunAction()
    {
        Debug.Log("Running action triggered!");
    }

    public void OnFootstep()
    {
        Debug.Log("Footstep event triggered");
    }
}
