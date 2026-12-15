using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, ICheckpointActivator
{
    [SerializeField] private int _maxHealth = 1;
    [SerializeField] private RespawnPlayer _respawnPlayer;
    private int _currentHealth;

    public event Action OnPlayerDeath;

    void Awake()
    {
        _respawnPlayer = FindFirstObjectByType<RespawnPlayer>();

        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;

        if(_currentHealth <= 0)
        {
            PlayerDeath();
        }
    }


    public void ResetHealth()

    {
        _currentHealth = _maxHealth;
    }


    public void PlayerDeath()
    {
        gameObject.SetActive(false);

        OnPlayerDeath?.Invoke();
    }

    public void ActivateCheckpoint(GameObject spawnPoint)
    {
        _respawnPlayer.SetRespawnPoint(spawnPoint);
    }
}
