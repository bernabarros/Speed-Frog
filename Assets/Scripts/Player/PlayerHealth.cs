using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 1;
    [SerializeField] private AudioSource _deathSfx;
    //[SerializeField] private RespawnPlayer _respawnPlayer;
    private int _currentHealth;
    private bool _isDying;
    public event Action OnPlayerDeath;

    void Awake()
    {
        //_respawnPlayer = FindFirstObjectByType<RespawnPlayer>();

        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (_isDying)
            return;

        _currentHealth -= damage;

        if(_currentHealth <= 0)
        {
            PlayerDeath();
            _deathSfx.Play();
        }
    }


    public void ResetHealth()
    {
        _currentHealth = _maxHealth;
    }

    public void PlayerDeath()
    {
        if (_isDying)
            return;

        _isDying = true;
        OnPlayerDeath?.Invoke();
    }

    public void CompleteRespawn()
    {
        _currentHealth = _maxHealth;
        _isDying = false;
    }
    /*
    public void ActivateCheckpoint(GameObject spawnPoint)
    {
        _respawnPlayer.SetRespawnPoint(spawnPoint);
    }
    */
}
