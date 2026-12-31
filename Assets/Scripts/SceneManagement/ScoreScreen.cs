using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScoreScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timeText;
    [SerializeField] private TMP_Text _prevTimeText;
    [SerializeField] private TMP_Text _prevScoreText;
    [SerializeField] private float _fadeDuration = .3f;
    private string levelName;
    private float prevScore;
    private float prevTime;
    private float curScore;
    private float curTime;

    [SerializeField] private Animator _blackScreen;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelChange levelChange = FindFirstObjectByType<LevelChange>();
        levelName = levelChange.CurrentLevelName;
        curScore = levelChange.SavedScore;
        curTime = levelChange.SavedTime;

        if (PlayerPrefs.HasKey(levelName + "_Score"))
        {
            prevScore = PlayerPrefs.GetFloat(levelName + "_Score");
        }
        else
        {
            prevScore = 0f;
        }

        if (PlayerPrefs.HasKey(levelName + "_Time"))
        {
            prevTime = PlayerPrefs.GetFloat(levelName + "_Time");
        }
        else
        {
            prevTime = 999999f;
        }

        _prevScoreText.text = prevScore.ToString("00000");
        _prevTimeText.text = string.Format("{0:00}.{1:00}.{2:00}", Mathf.FloorToInt(prevTime / 60), Mathf.FloorToInt(prevTime % 60), Mathf.FloorToInt((prevTime % 1) * 100));

        _scoreText.text = curScore.ToString("00000");
        _timeText.text = string.Format("{0:00}.{1:00}.{2:00}", Mathf.FloorToInt(curTime / 60), Mathf.FloorToInt(curTime % 60), Mathf.FloorToInt((curTime % 1) * 100));

        if (curScore > prevScore)
        {
            PlayerPrefs.SetFloat(levelName + "_Score", curScore);
        }

        if (curTime < prevTime)
        {
            PlayerPrefs.SetFloat(levelName + "_Time", curTime);
        }

        Destroy(levelChange.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BackToMenu()
    {
        StartCoroutine(FadeToBlackAndLoadScene(0));
    }

    IEnumerator FadeToBlackAndLoadScene(int sceneIndex)
    {
        _blackScreen.SetTrigger("FadeOut");
        yield return new WaitForSeconds(_fadeDuration);
        SceneManager.LoadScene(sceneIndex);
    }
}
