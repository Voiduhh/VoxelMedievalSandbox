using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Mouse Look Settings")]
    [SerializeField] [Range(0,100)] private float mouseSensitivity = 100f;

    public Transform playerBody;

    float xRotation = 0f;

    private PlayerInputManager inputManager;

    void Awake()
    {
        playerBody = transform.parent;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputManager = PlayerInputManager.Instance;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Get mouse input for looking
        float mouseX = inputManager.LookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = inputManager.LookInput.y * mouseSensitivity * Time.deltaTime;

        //Calculate x rotation and clamp it
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //Apply rotations
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
