using System.Collections;
using UnityEngine;

public class RespawnPlayer : MonoBehaviour
{
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private SpawnPoint _currentRespawnPoint;
    [SerializeField] private PauseMenu _pauseMenu;
    [SerializeField] private float _respawnFadeDuration = 0.5f;
    [SerializeField] private float _blackScreenHoldDuration = 0.2f;
    [SerializeField] private float _blinkInterval = 0.1f;

    private bool _isRespawning;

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
        if (_currentRespawnPoint == spawnPoint)
            return;

        if (_currentRespawnPoint != null)
            _currentRespawnPoint.DeactivateSpawnPoint();

        _currentRespawnPoint = spawnPoint;
    }

    public bool IsCurrentRespawnPoint(SpawnPoint spawnPoint) => _currentRespawnPoint == spawnPoint;

    public void PlayerRespawn()
    {
        if (_isRespawning)
            return;

        _isRespawning = true;
        StartCoroutine(RespawnSequence());
    }

    private IEnumerator RespawnSequence()
    {
        PlayerInputHandler inputHandler = _playerHealth.GetComponent<PlayerInputHandler>();
        RotativeMovement movement = _playerHealth.GetComponent<RotativeMovement>();
        GrapplingHook grapplingHook = _playerHealth.GetComponent<GrapplingHook>();
        Rigidbody2D playerBody = _playerHealth.GetComponent<Rigidbody2D>();

        bool inputWasEnabled = inputHandler != null && inputHandler.enabled;
        bool movementWasEnabled = movement != null && movement.enabled;
        bool bodyWasSimulated = playerBody != null && playerBody.simulated;

        inputHandler.enabled = false;
        movement.enabled = false;
        grapplingHook.CancelGrapple();
        playerBody.linearVelocity = Vector2.zero;
        playerBody.angularVelocity = 0f;
        playerBody.simulated = false;

        SpriteRenderer[] sprites = _playerHealth.GetComponentsInChildren<SpriteRenderer>(true);
        bool[] originalSpriteStates = new bool[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            originalSpriteStates[i] = sprites[i].enabled;

        Coroutine blinkRoutine = StartCoroutine(BlinkSprites(sprites, originalSpriteStates));

            _pauseMenu = FindFirstObjectByType<PauseMenu>();

            yield return _pauseMenu.FadeScreenToAlpha(1f, _respawnFadeDuration);
        yield return new WaitForSecondsRealtime(_blackScreenHoldDuration);

        ResetRotation(_playerHealth.transform);
        Vector3 spawnPosition = new Vector3(
            _currentRespawnPoint.transform.position.x,
            _currentRespawnPoint.transform.position.y,
            _playerHealth.transform.position.z);
        _playerHealth.transform.position = spawnPosition;

        {
            playerBody.position = spawnPosition;
            playerBody.linearVelocity = Vector2.zero;
            playerBody.angularVelocity = 0f;
        }

            movement.ResetMovementState();

        _playerHealth.ResetHealth();

            yield return _pauseMenu.FadeScreenToAlpha(0f, _respawnFadeDuration);

        StopCoroutine(blinkRoutine);
        for (int i = 0; i < sprites.Length; i++)
            sprites[i].enabled = originalSpriteStates[i];

            playerBody.simulated = bodyWasSimulated;
            movement.enabled = movementWasEnabled;
            inputHandler.enabled = inputWasEnabled;

        _playerHealth.CompleteRespawn();
        _isRespawning = false;
    }

    private IEnumerator BlinkSprites(SpriteRenderer[] sprites, bool[] originalSpriteStates)
    {
        float interval = Mathf.Max(_blinkInterval, 0.01f);
        bool visible = true;

        while (true)
        {
            yield return new WaitForSecondsRealtime(interval);
            visible = !visible;

            for (int i = 0; i < sprites.Length; i++)
                sprites[i].enabled = originalSpriteStates[i] && visible;
        }
    }

    private void ResetRotation(Transform parent)
    {
        parent.localRotation = Quaternion.identity;

        foreach (Transform child in parent)
            ResetRotation(child);
    }
}
