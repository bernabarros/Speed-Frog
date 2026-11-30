using UnityEngine;

public class PlayerAnimationHandler : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private PlayerInputHandler _input;
    private RotativeMovement _movement;

    private void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
        _movement = GetComponent<RotativeMovement>();

        if (_animator == null)
            _animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        bool walking = _movement.IsGrounded && Mathf.Abs(_input.GetMovementInput().x) > 0.1f;
        _animator.SetBool("IsWalking", walking);
        _animator.SetBool("IsJumping", _movement.IsJumping);
    }
}