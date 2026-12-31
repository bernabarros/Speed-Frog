using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    [SerializeField] private Switch _connectedSwitch;
    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        if (_connectedSwitch != null)
        {
            _connectedSwitch.OnSwitchActivated += Open;
        }
    }

    private void OnDisable()
    {
        if (_connectedSwitch != null)
        {
            _connectedSwitch.OnSwitchActivated -= Open;
        }
    }

    private void Open()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = false;
        }
        else
        {
            GetComponentInChildren<MeshRenderer>().enabled = false;
        }
        _boxCollider2D.enabled = false;

        FindFirstObjectByType<PlayerAnimationHandler>().PlayTriggerSfx();
    }
}
