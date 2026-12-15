using UnityEngine;

public class RespawnPlayer : MonoBehaviour
{
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private GameObject _currentRespawnPoint;
    private GameObject _previousRespawnPoint;

    private void Awake()
    {
        _playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    private void OnEnable()
    {
        _playerHealth.OnPlayerDeath += PlayerRespawn;
    }

    private void OnDisable()
    {
        _playerHealth.OnPlayerDeath -= PlayerRespawn;
    }

    public void SetRespawnPoint(GameObject spawnPoint)
    {
        if(_currentRespawnPoint != null)
        {
            _previousRespawnPoint = _currentRespawnPoint;
            _previousRespawnPoint.GetComponent<Renderer>().material.color = Color.blue;
        }
        spawnPoint.GetComponent<Renderer>().material.color = Color.cyan;
        _currentRespawnPoint = spawnPoint;
    }

    public void PlayerRespawn()
    {
        _playerHealth.ResetHealth();
        _playerHealth.transform.gameObject.SetActive(true);
        _playerHealth.transform.position = _currentRespawnPoint.transform.position;
    }
}
