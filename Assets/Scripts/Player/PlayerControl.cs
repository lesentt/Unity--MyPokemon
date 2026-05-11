
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerControl : MonoBehaviour
{

    [Header("组件引用")]
    public Transform cameraTransform;

    public float gravity = 20.0f;        // 重力

    [Header("视角参数")]
    public float mouseSensitivity = 150f;   // 鼠标灵敏度
    public float maxAngle = 20f;         // 垂直视角限制（防止抬头或低头过度）

    private float jumpHeight = 2.0f;//跳跃初速度

    private float jumpForce;
    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0f;
    private Animator am;// 存储垂直旋转角度

    void Start()
    {
        am=GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        jumpForce = Mathf.Sqrt(jumpHeight * 2f * gravity);
        // 确保摄像机被设置
        if (cameraTransform == null)
        {
            Debug.LogError("PlayerControllerCombined: 摄像机 Transform 尚未设置！请在 Inspector 中拖入主摄像机。");
            enabled = false;
            return;
        }

        // 锁定鼠标光标到屏幕中心并隐藏
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleLook();
        HandleAction();
    }
    private void HandleAction()
    {
        // 检查是否有WASD输入
        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                        Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);
        if (isMoving)
        {
            Player.Instance.setSpeed(3);
            am.SetBool("walk", true);
            am.SetBool("idle", false);
            am.SetBool("run", false);
            if (Input.GetKey(KeyCode.LeftShift))
                {
                Player.Instance.setSpeed(5);
                am.SetBool("walk", true);
                am.SetBool("idle", false);
                am.SetBool("run", true);
                }
        }
        else
        {
            am.SetBool("walk", false);
            am.SetBool("idle", true);
            am.SetBool("run", false);
    
        }
    }
    // --- 移动逻辑 ---
    private void HandleMovement()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            if(Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        // 1. 获取 WASD 输入
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 2. 计算基于摄像机方向的水平移动向量
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 desiredMove = (forward * z) + (right * x);

        float currentYVelocity = moveDirection.y;
        
        // 如果角色在地面上
        if (controller.isGrounded)
        {
            // 角色移动方向（水平分量）
            moveDirection = desiredMove.normalized * Player.Instance.getSpeed();

            // 【粘性重力】: 确保角色“粘”在地面上
            moveDirection.y = -2f;
        }
       
        // 3. 持续施加重力
        moveDirection.y -= gravity * Time.deltaTime;

        // 4. 应用移动
        controller.Move(moveDirection * Time.deltaTime);
    }

    // --- 视角逻辑 ---
    private void HandleLook()
    {
        // 1. 获取鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 2. 水平旋转 (Y 轴) - 应用到玩家主体
        // 玩家的身体跟着水平旋转，以便面向移动方向
        transform.Rotate(Vector3.up * mouseX);

        // 3. 垂直旋转 (X 轴) - 应用到摄像机本身
        rotationX -= mouseY;
        // 限制垂直角度（抬头/低头）
        rotationX = Mathf.Clamp(rotationX, -maxAngle, maxAngle);


       
    }
}