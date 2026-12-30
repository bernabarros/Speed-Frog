using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionAsset _inputActions;

    [SerializeField] private InputActionReference _movementInput;
    [SerializeField] private InputActionReference _jumpAction;
    [SerializeField] private InputActionReference _grappleAction;
    [SerializeField] private InputActionReference _pauseMenuAction;

    [SerializeField] private PauseMenu _pauseMenu;

    [SerializeField] private RotativeMovement _rotativeMovement;
    [SerializeField] private GrapplingHook _grapplingHook;

    private Vector2 previousMovBeforeZero;

    public void SetInputActions(InputActionAsset inputActions)
    {
        _inputActions = inputActions;
    }

    void Start()
    {
        if (_inputActions == null && _pauseMenuAction != null)
            _inputActions = _pauseMenuAction.action.actionMap.asset;

        SwitchToGameplay();
        _rotativeMovement = GetComponent<RotativeMovement>();
        _grapplingHook = GetComponent<GrapplingHook>();
        previousMovBeforeZero = Vector2.right;
    }

    private void Update()
    {
        Vector2 movementInput = _movementInput.action.ReadValue<Vector2>();

        if (_jumpAction.action.triggered)
        {
            _rotativeMovement.Jump(movementInput);
        }

        if (movementInput.magnitude > 0.1f)
        {
            previousMovBeforeZero = movementInput;
        }

        bool grappleHeld = _grappleAction.action.IsPressed();
        _grapplingHook.SetAimState(previousMovBeforeZero, grappleHeld);

        if (grappleHeld)
        {
            _grapplingHook.UseGrapple(previousMovBeforeZero);
        }

        bool pauseTriggered = _pauseMenuAction.action.triggered;
        InputAction cancelAction = _inputActions.FindAction("UI/Cancel");
        bool cancelTriggered = cancelAction.triggered;

        if (pauseTriggered || cancelTriggered)
            _pauseMenu.TogglePause();
    }

    public Vector2 GetMovementInput()
    {
        return _movementInput.action.ReadValue<Vector2>();
    }

    public void SwitchToUI()
    {
        InputActionMap playerMap = _inputActions.FindActionMap("Player");
        InputActionMap uiMap = _inputActions.FindActionMap("UI");

        playerMap.Disable();
        uiMap.Enable();
    }

    public void SwitchToGameplay()
    {
        InputActionMap uiMap = _inputActions.FindActionMap("UI");
        InputActionMap playerMap = _inputActions.FindActionMap("Player");

        uiMap.Disable();
        playerMap.Enable();
    }
}
