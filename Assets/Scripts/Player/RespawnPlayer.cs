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
            _previousRespawnPoint.GetComponent<SpriteRenderer>().color = Color.blue;
            _previousRespawnPoint.GetComponent<SpawnPoint>().GetLightSource().SetActive(false);
        }
        spawnPoint.GetComponent<SpriteRenderer>().color = Color.cyan;
         _previousRespawnPoint.GetComponent<SpawnPoint>().GetLightSource().SetActive(true);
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
