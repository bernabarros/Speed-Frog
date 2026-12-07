using UnityEngine;

public class PlayerAnimationHandler : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    [SerializeField] private PlayerInputHandler _input;
    [SerializeField] private RotativeMovement _movement;
    [SerializeField] private SpriteRenderer _spriteRenderer;


    private void Update()
    {
        bool walking = _movement.IsGrounded && Mathf.Abs(_movement.GetHorizontalSpeed()) > 0.1f;
        _animator.SetBool("IsWalking", walking);
        _animator.SetBool("IsJumping", _movement.IsJumping);
        _animator.SetBool("IsFlipped", _spriteRenderer.flipX);
    }
}