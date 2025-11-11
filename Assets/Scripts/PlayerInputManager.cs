using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset playerControls;

    [Header("Action Map Name References")]
    [SerializeField] private string actionMapName = "Player";

    [Header("Action Names")]
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string lookActionName = "Look";
    [SerializeField] private string jumpActionName = "Jump";
    [SerializeField] private string sprintActionName = "Sprint";
    [SerializeField] private string crouchActionName = "Crouch";
   
    [SerializeField] private string flyActionName = "Fly";

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;

    
    private InputAction flyAction;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpInput { get; private set; }
    public float SprintInput { get; private set; }
    public bool CrouchInput { get; private set; }
    public bool FlyInput { get; private set; }

    public static PlayerInputManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        //Setting the actions from the action map
        moveAction = playerControls.FindActionMap(actionMapName).FindAction(moveActionName);
        lookAction = playerControls.FindActionMap(actionMapName).FindAction(lookActionName);
        jumpAction = playerControls.FindActionMap(actionMapName).FindAction(jumpActionName);
        sprintAction = playerControls.FindActionMap(actionMapName).FindAction(sprintActionName);
        crouchAction = playerControls.FindActionMap(actionMapName).FindAction(crouchActionName);
        flyAction = playerControls.FindActionMap(actionMapName).FindAction(flyActionName);

        RegisterInputActions();
    }

    void RegisterInputActions()
    {
        moveAction.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        moveAction.canceled += ctx => MoveInput = Vector2.zero;

        lookAction.performed += ctx => LookInput = ctx.ReadValue<Vector2>();
        lookAction.canceled += ctx => LookInput = Vector2.zero;

        jumpAction.performed += ctx => JumpInput = true;
        jumpAction.canceled += ctx => JumpInput = false;

        crouchAction.performed += ctx => CrouchInput = true;
        crouchAction.canceled += ctx => CrouchInput = false;

        flyAction.performed += ctx => FlyInput = true;
        flyAction.canceled += ctx => FlyInput = false;

        sprintAction.performed += ctx => SprintInput = ctx.ReadValue<float>();
        sprintAction.canceled += ctx => SprintInput = 0f;
    }

    //Enable on load
    private void OnEnable()
    {
        moveAction.Enable();
        lookAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();
        crouchAction.Enable();
        flyAction.Enable();
    }
    //Disable on unload
    private void OnDisable()
    {
        moveAction.Disable();
        lookAction.Disable();
        jumpAction.Disable();
        sprintAction.Disable();
        crouchAction.Disable();
        flyAction.Disable();
    }

}
