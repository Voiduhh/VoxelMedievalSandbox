using NUnit.Framework;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public CharacterController characterController;
    private PlayerInputManager inputManager;
    private Transform playerTransform;
    [Header("Player Movement Settings")]
    public float speed = 5.0f;
    public float gravity = -9.81f;
    public float jumpHeight = 1f;
    [Header("Player Flying Settings")]
    public float flySpeed = 10.0f;
    private bool isFlying = false;
    private Vector3 playerVelocity;
    private bool isGrounded;

    void Awake()
    {
        characterController = gameObject.GetComponent<CharacterController>();
        inputManager = PlayerInputManager.Instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetPlayerCenter();
        playerTransform = transform;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        if (inputManager.FlyInput)
        {
            isFlying = !isFlying;
            characterController.enabled = !isFlying;
        }

        if (isFlying)
        {
            Flying();
        }
        else
        {
            PlayerMove();
        }
    }

    void SetPlayerCenter()
    {
        //Calculate center of the world
        int worldCenterIndex = World.Instance.worldSize / 2;
        float worldCenterX = worldCenterIndex * World.Instance.chunkSize;
        float worldCenterZ = worldCenterIndex * World.Instance.chunkSize;

        float noiseValue = GlobalNoise.GetGlobalNoiseValue(worldCenterX, worldCenterZ, World.Instance.noiseArray);

        //Normalize noise value to height
        float normalizedNoiseValue = (noiseValue + 1) / 2; // Assuming noiseValue is in range [-1, 1]

        //Calculate height based on maxHeight
        float maxHeight = normalizedNoiseValue * World.Instance.maxHeight;

        //Adjust the height for player (player height of 2 units)
        maxHeight += 1.5f;

        //Set player position above the terrain
        transform.position = new Vector3(worldCenterX, maxHeight, worldCenterZ);
    }

    void PlayerMove()
    {
        isGrounded = characterController.isGrounded;
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f; // Small negative value to keep the player grounded
        }

        Vector2 moveInput = inputManager.MoveInput;
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        characterController.Move(move * speed * Time.deltaTime);

        if (inputManager.JumpInput && isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        playerVelocity.y += gravity * Time.deltaTime;
        characterController.Move(playerVelocity * Time.deltaTime);
    }

    void Flying()
    {
        float x = inputManager.MoveInput.x;
        float z = inputManager.MoveInput.y;
        float y = inputManager.JumpInput ? 1 : inputManager.CrouchInput ? -1 : 0;

        Vector3 flyDirection = (transform.right * x + transform.forward * z + transform.up * y).normalized;

        transform.position += flyDirection * flySpeed * Time.deltaTime;
    }
    //Returns the player's current position
    public Vector3 GetPlayerPosition()
    {
        return playerTransform.position;
    }
}
