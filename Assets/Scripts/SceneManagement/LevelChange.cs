using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelChange : MonoBehaviour
{
    [SerializeField] private int _levelIndex;
    [SerializeField] private InputActionReference _changeLevelAction;
    [SerializeField] private bool _saveScore = true;
    [SerializeField] private string _curLvlName;
    [SerializeField] private float _fadeDuration = 0.5f;

    private float score;
    private float time;
    private bool isChangingLevel;

    public float SavedScore => score;
    public float SavedTime => time;
    public string CurrentLevelName => _curLvlName;

    void Update()
    {
        if (_changeLevelAction.action.triggered)
        {
            BeginLevelChange();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isChangingLevel)
        {
            if (_saveScore)
            {
                DontDestroyOnLoad(gameObject);
            }
            BeginLevelChange();
        }
    }

    private void BeginLevelChange()
    {
        if (isChangingLevel)
            return;

        PauseMenu pauseMenu = FindFirstObjectByType<PauseMenu>();
        isChangingLevel = true;

        if (_saveScore)
            SaveScore();

        FindFirstObjectByType<TimerSystem>().StopTimer();
        Time.timeScale = 0f;

        StartCoroutine(FadeAndLoadLevel(pauseMenu));
    }

    private IEnumerator FadeAndLoadLevel(PauseMenu pauseMenu)
    {
        yield return pauseMenu.FadeScreenToAlpha(1f, _fadeDuration);
        Time.timeScale = 1f;
        SceneManager.LoadScene(_levelIndex);
    }

    private void SaveScore()
    {
        ScoreSystem scoreSystem = FindFirstObjectByType<ScoreSystem>();
        TimerSystem timerSystem = FindFirstObjectByType<TimerSystem>();

        score = scoreSystem.GetScoreTotal();
        time = timerSystem.GetCurrentTime();
    }
}
