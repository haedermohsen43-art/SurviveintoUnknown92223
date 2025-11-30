using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float mouseSensitivity = 100f;

    private CharacterController characterController;
    private Vector3 velocity;
    //private float xRotation = 0f;

    // جديد: مرجع لسكربت اهتزاز الكاميرا
    private CameraShake cameraShake;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        
        // جديد: الحصول على سكربت CameraShake من الكاميرا الابنة
        cameraShake = GetComponentInChildren<CameraShake>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // === حركة الماوس (الدوران الأفقي) ===
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        // === حركة اللاعب (WASD) ===
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // جديد: التحقق مما إذا كان اللاعب يتحرك
        bool isMoving = (Mathf.Abs(horizontalInput) > 0.1f || Mathf.Abs(verticalInput) > 0.1f);

        // جديد: تشغيل أو إيقاف الاهتزاز بناءً على الحركة
        if (isMoving)
        {
            cameraShake.StartShake();
        }
        else
        {
            cameraShake.StopShake();
        }

        Vector3 moveDirection = transform.right * horizontalInput + transform.forward * verticalInput;
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);

    
        // === الجاذبية ===
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
}