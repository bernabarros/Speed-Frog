using System;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject _lightSource;
    [SerializeField] private RespawnPlayer _respawnPlayer;
    [SerializeField] private AudioSource _checkSfx;

    private bool isActive = false;
    private SpriteRenderer spriteRenderer;
    public event Action<SpawnPoint> OnSpawnPointActivated;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        if (isActive)
        {
            return;
        }

        if (other.GetComponent<PlayerHealth>() != null)
        {
            if (!_respawnPlayer.IsCurrentRespawnPoint(this))
                _checkSfx.Play();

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
        isActive = true;
        spriteRenderer.color = Color.cyan;
        _lightSource.SetActive(true);

        OnSpawnPointActivated?.Invoke(this);
    }

    public void DeactivateSpawnPoint()
    {
        isActive = false;
        _lightSource.SetActive(false);
        spriteRenderer.color = Color.blue;
    }
}
