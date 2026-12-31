using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button _newGameButton;
    [SerializeField] private Button _firstLevelButton;
    [SerializeField] private Button[] _btns;
    [SerializeField] private GameObject _levelSelectScreen;
    [SerializeField] private GameObject _mainMenuScreen;
    [SerializeField] private Animator _fadeScreen;
    [SerializeField] private float _fadeDuration = 0.3f;

    [SerializeField] private TMP_Text _lvl1Score;
    [SerializeField] private TMP_Text _lvl1Time;

    private void Start()
    {
        _newGameButton.Select();
        LoadLevelScore("1", _lvl1Score, _lvl1Time);
    }
    public void NewGame()
    {
        _mainMenuScreen.SetActive(false);
        _levelSelectScreen.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_firstLevelButton.gameObject);
    }

    public void BackToMenu()
    {
        _mainMenuScreen.SetActive(true);
        _levelSelectScreen.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_newGameButton.gameObject);
    }

    public void LoadLevel(int levelIndex)
    {
        StartCoroutine(FadeAndLoadLevel(levelIndex));
    }

    public void ExitGame()
    {
        StartCoroutine(FadeAndExit());
    }

    IEnumerator FadeAndLoadLevel(int levelIndex)
    {
        _fadeScreen.SetTrigger("FadeOut");
        yield return new WaitForSeconds(_fadeDuration);
        SceneManager.LoadScene(levelIndex);
    }

    IEnumerator FadeAndExit()
    {
        _fadeScreen.SetTrigger("FadeOut");
        yield return new WaitForSeconds(_fadeDuration);
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    void Update()
    {
        foreach (Button btn in _btns)
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == btn.gameObject)
            {
                btn.GetComponentInChildren<TMP_Text>().color = Color.green;
            }
            else
            {
                btn.GetComponentInChildren<TMP_Text>().color = Color.gray;
            }
        }
    }

    private void LoadLevelScore(string levelName, TMP_Text _lvlScore, TMP_Text _lvlTime) {
        if (PlayerPrefs.HasKey("Level"+levelName+"_Score"))
        {
            float score = PlayerPrefs.GetFloat("Level"+levelName+"_Score");
            _lvlScore.text = score.ToString("00000");
        }
        else
        {
            _lvlScore.text = "00000";
        }

        if (PlayerPrefs.HasKey("Level"+levelName+"_Time"))
        {
            float time = PlayerPrefs.GetFloat("Level"+levelName+"_Time");
            _lvlTime.text = string.Format("{0:00}.{1:00}.{2:00}", Mathf.FloorToInt(time / 60), Mathf.FloorToInt(time % 60), Mathf.FloorToInt((time % 1) * 100));
        }
        else
        {
            _lvlTime.text = "99.99.99";
        }

    }
}
