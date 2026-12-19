using UnityEngine;
using TMPro;

public class TimerSystem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;
    private float timer = 0f;
    private bool tiktok = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _timerText.text = "00.00.00";
    }

    // Update is called once per frame
    void Update()
    {
        if (tiktok)
        {
            timer += Time.deltaTime;
        }

        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        int milliseconds = Mathf.FloorToInt((timer % 1) * 100);

        _timerText.text = string.Format("{0:00}.{1:00}.{2:00}", minutes, seconds, milliseconds);
    }

    public float GetCurrentTime()
    {
        return timer;
    }

    public void StopTimer()
    {
        tiktok = false;
    }
}