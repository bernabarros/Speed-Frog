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

    private void Start()
    {
        _newGameButton.Select();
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
}
