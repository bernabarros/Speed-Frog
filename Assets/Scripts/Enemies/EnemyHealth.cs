using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    [SerializeField] private int _maxHealth = 2;
    [SerializeField] private ScoreSystem _scoreSystem;

    [SerializeField] private float _damageCooldown = 1f;

    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashInterval = 0.1f;

    [SerializeField] private GameObject _mainObject;
    [SerializeField] private GameObject _deathEffectPrefab;
    private int _currentHealth;
    private float _nextDamageTime;

    private SpriteRenderer[] _spriteRenderers;
    private Color[] _originalColors;

    void Awake()
    {
        _scoreSystem = FindFirstObjectByType<ScoreSystem>();

        _currentHealth = _maxHealth;

        _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        _originalColors = new Color[_spriteRenderers.Length];

        for (int i = 0; i < _spriteRenderers.Length; i++)
        {
            _originalColors[i] = _spriteRenderers[i].color;
        }
    }

    public void TakeDamage(int damage)
    {
        // Check if the enemy is still in its damage cooldown.
        if (Time.time < _nextDamageTime)
        {
            return;
        }

        _currentHealth -= damage;
        _nextDamageTime = Time.time + _damageCooldown;

        if(_currentHealth <= 0)
        {
            EnemyDeath();
            return;
        }

        StartCoroutine(FlashDuringCooldown());
    }

    private IEnumerator FlashDuringCooldown()
    {
        float endTime = Time.time + _damageCooldown;
        float interval = Mathf.Max(0.01f, _flashInterval);

        while (Time.time < endTime)
        {
            // Flash color.
            SetSpriteColor(_flashColor);
            yield return new WaitForSeconds(interval);

            // Restore original color.
            RestoreSpriteColors();
            yield return new WaitForSeconds(interval);
        }

        // Make sure original colors are restored.
        RestoreSpriteColors();
    }

    private void SetSpriteColor(Color color)
    {
        foreach (SpriteRenderer sprite in _spriteRenderers)
        {
            sprite.color = color;
        }
    }

    private void RestoreSpriteColors()
    {
        for (int i = 0; i < _spriteRenderers.Length; i++)
        {
            if (_spriteRenderers[i] != null)
            {
                _spriteRenderers[i].color = _originalColors[i];
            }
        }
    }

    public void EnemyDeath()
    {
        _scoreSystem.AddScore(20);
        GameObject deathEffect = Instantiate(_deathEffectPrefab, transform.position, transform.rotation);
        Destroy(deathEffect, 2f);
        Destroy(_mainObject);
    }
}
