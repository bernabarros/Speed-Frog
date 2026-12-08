using UnityEngine;

public class SpriteRotationPlayer : MonoBehaviour
{
    private SpriteRenderer _sR;
    private bool canFlip = true;

    private void Awake()
    {
        _sR = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
    }

    public void FlipSprite(float horizontalInput, bool canFlip = true)
    {
        if (!canFlip) return;
        if (horizontalInput > 0.1f)
        {
            _sR.flipX = false;
        }
        else if (horizontalInput < -0.1f)
        {
            _sR.flipX = true;
        }
    }
}
