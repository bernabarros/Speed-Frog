using System;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject _lightSource;
    [SerializeField] private RespawnPlayer _respawnPlayer;

    private bool _isActive = false;
    private SpriteRenderer _spriteRenderer;
    public event Action<SpawnPoint> OnSpawnPointActivated;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        OnSpawnPointActivated += _respawnPlayer.SetRespawnPoint;
    }

    private void OnDisable()
    {
        OnSpawnPointActivated -= _respawnPlayer.SetRespawnPoint;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(_isActive)
        {
            return;
        }

        if(other.GetComponent<PlayerHealth>() != null)
        {
            ActivateSpawnPoint();
        }
        /*
        ICheckpointActivator activator =
            other.GetComponentInParent<ICheckpointActivator>();

        if (activator != null)
        {
            activator.ActivateCheckpoint(gameObject);
        }
        */
    }

    public GameObject GetLightSource()
    {
        return _lightSource;
    }

    public void ActivateSpawnPoint()
    {
        _isActive = true;
        _spriteRenderer.color = Color.cyan;
        _lightSource.SetActive(true);

        OnSpawnPointActivated?.Invoke(this);
    }

    public void DeactivateSpawnPoint()
    {
        _isActive = false;
        _lightSource.SetActive(false);
        _spriteRenderer.color = Color.blue;
    }
}
