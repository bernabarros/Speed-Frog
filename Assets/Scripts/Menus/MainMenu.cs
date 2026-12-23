using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private int _levelIndex = 1;
    [SerializeField] private Button newGameButton;

    private void Start()
    {
        newGameButton.Select();
    }
    public void NewGame()
    {
        SceneManager.LoadScene(_levelIndex);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
        #else
            Application.Quit();
        #endif
    }
}
