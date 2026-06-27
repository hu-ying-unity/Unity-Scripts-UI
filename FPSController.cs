using UnityEngine;

public class FPSController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float lookSpeed = 2f;
    public float lookXLimit = 80f;
    public float keyboardRotateSpeed = 90f;

    private CharacterController characterController;
    private Camera playerCamera;
    private float rotationX = 0;

    [HideInInspector] public bool enableMouseLook = true;   // 控制是否允许右键旋转视角
    [HideInInspector] public bool enableMovement = true;     // 控制移动

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();

        // 初始光标不锁定，因为旋转需要按住右键
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
        HandleKeyboardRotation();
        UpdateCursorState();
    }

    void HandleMovement()
    {
        if (!enableMovement) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        characterController.Move(move * walkSpeed * Time.deltaTime);

        if (!characterController.isGrounded)
            characterController.Move(Physics.gravity * Time.deltaTime);
    }

    void HandleMouseLook()
    {
        // 只有 enableMouseLook 为 true 且按住鼠标右键时才旋转视角
        if (!enableMouseLook || !Input.GetMouseButton(1)) return;

        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;

        transform.Rotate(Vector3.up * mouseX);

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
    }

    void HandleKeyboardRotation()
    {
        float rotateInput = 0;
        if (Input.GetKey(KeyCode.Q))
            rotateInput -= 1;
        if (Input.GetKey(KeyCode.E))
            rotateInput += 1;

        transform.Rotate(Vector3.up, rotateInput * keyboardRotateSpeed * Time.deltaTime);
    }

    void UpdateCursorState()
    {
        if (!enableMouseLook) return;

        if (Input.GetMouseButton(1))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}