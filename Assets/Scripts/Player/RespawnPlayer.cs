using UnityEngine;

public class RespawnPlayer : MonoBehaviour
{
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private SpawnPoint _currentRespawnPoint;
    //private GameObject _previousRespawnPoint;

/*
    private void Awake()
    {
        _playerHealth = FindFirstObjectByType<PlayerHealth>();
    }
*/
    private void OnEnable()
    {
        _playerHealth.OnPlayerDeath += PlayerRespawn;
    }

    private void OnDisable()
    {
        _playerHealth.OnPlayerDeath -= PlayerRespawn;
    }

    public void SetRespawnPoint(SpawnPoint spawnPoint)
    {
        if(_currentRespawnPoint != null)
        {
            _currentRespawnPoint.DeactivateSpawnPoint();
        }
        
        _currentRespawnPoint = spawnPoint;
    }

    public void PlayerRespawn()
    {
        _playerHealth.ResetHealth();
        ResetRotation(_playerHealth.transform);
        _playerHealth.transform.gameObject.SetActive(true);
        _playerHealth.transform.position = _currentRespawnPoint.transform.position;
    }
    
    private void ResetRotation(Transform parent)
    {
        parent.localRotation = Quaternion.identity;

        foreach(Transform child in parent)
        {
            ResetRotation(child);
        }
    }    
}
