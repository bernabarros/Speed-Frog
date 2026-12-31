using System;
using UnityEngine;

public class Switch : MonoBehaviour
{
    [SerializeField] private bool _switchStatus = false;
    private SpriteRenderer _spriteRenderer;
    public bool SwitchStatus => _switchStatus;
    public event Action OnSwitchActivated;
    [SerializeField] private Color onColor = Color.lightBlue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    public void Activate()
    {
        if(_switchStatus)
        {
            return;
        }
        
        _switchStatus = true;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = onColor;
        }

        FindFirstObjectByType<PlayerAnimationHandler>().PlayTriggerSfx();
        

        OnSwitchActivated?.Invoke();
    }
    
}
