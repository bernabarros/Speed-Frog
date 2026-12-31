using UnityEngine;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    private int scoreTotal;
    [SerializeField] private TextMeshProUGUI _scoreTotalText;
    [SerializeField] private AudioSource _coinSfx;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _scoreTotalText.text = scoreTotal.ToString("D5");
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            _coinSfx.Play();
            Destroy(collision.gameObject);
            AddScore(10);
        }
    }

    public void AddScore(int _score)
    {
        scoreTotal += _score;
        _scoreTotalText.text = scoreTotal.ToString("D5");
    }

    public float GetScoreTotal()
    {
        return scoreTotal;
    }
}
