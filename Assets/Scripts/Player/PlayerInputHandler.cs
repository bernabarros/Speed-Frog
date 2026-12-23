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

    void Start()
    {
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

        if (_grappleAction.action.triggered)
        {
            _grapplingHook.UseGrapple(previousMovBeforeZero);
        }

        if( _pauseMenuAction.action.triggered)
        {
            _pauseMenu.TogglePause();
        }
    }

    public Vector2 GetMovementInput()
    {
        return _movementInput.action.ReadValue<Vector2>();
    }

    public void SwitchToUI()
    {
        _inputActions.FindActionMap("Player").Disable();
        _inputActions.FindActionMap("UI").Enable();
    }

    public void SwitchToGameplay()
    {
        _inputActions.FindActionMap("UI").Disable();
        _inputActions.FindActionMap("Player").Enable();
    }
}
