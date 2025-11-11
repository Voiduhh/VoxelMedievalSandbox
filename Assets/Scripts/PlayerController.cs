using NUnit.Framework;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public CharacterController characterController;
    public Transform cameraTransform;

    private PlayerInputManager inputManager;

    public float speed = 5.0f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    private Vector3 playerVelocity;
    private bool isGrounded;

    void Awake()
    {
        characterController = gameObject.AddComponent<CharacterController>();
        inputManager = PlayerInputManager.Instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetPlayerCenter();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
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
            playerVelocity.y = 0f;
        }

        Vector3 move = new Vector3(inputManager.MoveInput.x, 0, inputManager.MoveInput.y);

        move = cameraTransform.forward * move.z + cameraTransform.right * move.x;
        move.y = 0f; // Prevent moving up/down when looking up/down

        characterController.Move(move * Time.deltaTime * speed);

        //Change the height position of player
        if (inputManager.JumpInput && isGrounded)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -3f * gravity);
        }

        playerVelocity.y += gravity * Time.deltaTime;
        characterController.Move(playerVelocity * Time.deltaTime);
    }
}
