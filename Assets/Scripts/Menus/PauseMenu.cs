using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _confirmationPanel;

    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _exitToMainMenuButton;

    [SerializeField] private Button _yesButton;
    [SerializeField] private Button _noButton;
    
    [SerializeField] private InputActionAsset _inputActions;
    [SerializeField] private PlayerInputHandler _playerInputHandler;

    private bool _isPaused;

    private void Start()
    {
        _pausePanel.SetActive(false);
        _confirmationPanel.SetActive(false);

        _isPaused = false;
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        _isPaused = true;

        _pausePanel.SetActive(true);
        Time.timeScale = 0f;

        _playerInputHandler.SwitchToUI();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
    }

    public void ResumeGame()
    {
        _isPaused = false;

        _pausePanel.SetActive(false);
        _confirmationPanel.SetActive(false);

        Time.timeScale = 1f;

        _playerInputHandler.SwitchToGameplay();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenExitConfirmation()
    {
        _pausePanel.SetActive(false);
        _confirmationPanel.SetActive(true);

        EventSystem.current.SetSelectedGameObject(_noButton.gameObject);
    }

    public void ConfirmExit()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void CancelExit()
    {
        _confirmationPanel.SetActive(false);
        _pausePanel.SetActive(true);

        EventSystem.current.SetSelectedGameObject(_exitToMainMenuButton.gameObject);
    }

    public void TogglePause()
    {
        if (_isPaused)
            ResumeGame();
        else
            PauseGame();
    }
}
