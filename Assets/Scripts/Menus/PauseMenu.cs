using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private float _animationDuration = 0.25f;
    [SerializeField] private AnimationCurve _animationCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [SerializeField] private Button _resumeButton;
    [SerializeField] private Image _fadeScreen;
    [SerializeField] private float _quitFadeDuration = 0.5f;
    
    [SerializeField] private InputActionAsset _inputActions;
    [SerializeField] private PlayerInputHandler _playerInputHandler;
    [SerializeField] private Button[] _btns;
    [SerializeField] private AudioSource _music;
    [SerializeField] private AudioSource _pauseSfx;

    private bool _isPaused;
    private RectTransform _pausePanelRect;
    private Vector2 _pausePanelShownPosition;
    private Coroutine _pauseAnimation;
    private bool _isTransitioning;

    private void Start()
    {
        if (_playerInputHandler == null)
            _playerInputHandler = FindFirstObjectByType<PlayerInputHandler>();
        if (_playerInputHandler != null)
            _playerInputHandler.SetInputActions(_inputActions);

        _pausePanelRect = _pausePanel.GetComponent<RectTransform>();
        _pausePanelShownPosition = _pausePanelRect.anchoredPosition;

        _pausePanel.SetActive(false);

        Color color = _fadeScreen.color;
        color.a = 0f;
        _fadeScreen.color = color;
        _fadeScreen.raycastTarget = false;

        _isPaused = false;
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (_music != null)
            _music.Pause();

        _pauseSfx.Play();

        if (_pauseAnimation != null)
            StopCoroutine(_pauseAnimation);

        _isPaused = true;

        _pausePanel.SetActive(true);
        _pausePanelRect.anchoredPosition =
            _pausePanelShownPosition - new Vector2(_pausePanelRect.rect.width, 0f);
        _pauseAnimation = StartCoroutine(AnimatePausePanel(true));

        Time.timeScale = 0f;

        if (_playerInputHandler != null)
            _playerInputHandler.SwitchToUI();

        EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
    }

    public void ResumeGame()
    {
        if (_music != null)
            _music.UnPause();
        _isPaused = false;

        _pauseSfx.Play();

        Time.timeScale = 1f;

        if (_playerInputHandler != null)
            _playerInputHandler.SwitchToGameplay();

        if (_pauseAnimation != null)
            StopCoroutine(_pauseAnimation);

        _pauseAnimation = StartCoroutine(AnimatePausePanel(false));
    }

    private IEnumerator AnimatePausePanel(bool show)
    {
        Vector2 hiddenPosition = _pausePanelShownPosition -
            new Vector2(_pausePanelRect.rect.width, 0f);

        Vector2 startPosition = _pausePanelRect.anchoredPosition;
        Vector2 endPosition = show ? _pausePanelShownPosition : hiddenPosition;
        float elapsed = 0f;
        float duration = Mathf.Max(_animationDuration, Mathf.Epsilon);

        _pausePanelRect.anchoredPosition = startPosition;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float easedProgress = _animationCurve.Evaluate(progress);

            _pausePanelRect.anchoredPosition =
                Vector2.LerpUnclamped(startPosition, endPosition, easedProgress);

            yield return null;
        }

        _pausePanelRect.anchoredPosition = endPosition;

        if (!show)
            _pausePanel.SetActive(false);

        _pauseAnimation = null;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ConfirmExit()
    {
        if (_isTransitioning)
            return;

        _isTransitioning = true;
        _pauseSfx.Play();
        StartCoroutine(FadeToMainMenu());
    }

    private IEnumerator FadeToMainMenu()
    {
        yield return FadeScreenToAlpha(1f, _quitFadeDuration);
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public IEnumerator FadeScreenToAlpha(float targetAlpha, float duration)
    {
        targetAlpha = Mathf.Clamp01(targetAlpha);
        duration = Mathf.Max(duration, Mathf.Epsilon);

        _fadeScreen.gameObject.SetActive(true);
        _fadeScreen.transform.SetAsLastSibling();
        _fadeScreen.raycastTarget = true;

        float startAlpha = _fadeScreen.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float easedProgress = Mathf.Clamp01(_animationCurve.Evaluate(progress));
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, easedProgress);
            _fadeScreen.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        _fadeScreen.color = new Color(0f, 0f, 0f, targetAlpha);
        _fadeScreen.raycastTarget = targetAlpha > 0f;
    }

    public void TogglePause()
    {
        if (_isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    void Update()
    {
        foreach (Button btn in _btns)
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == btn.gameObject)
            {
                btn.GetComponentInChildren<TMP_Text>().color = Color.darkGreen;
            }
            else
            {
                btn.GetComponentInChildren<TMP_Text>().color = Color.gray;
            }
        }
    }
}
