using UnityEngine;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    private int _scoreTotal;
    [SerializeField] private TextMeshProUGUI _scoreTotalText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _scoreTotalText.text = _scoreTotal.ToString("D5");
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            Destroy(collision.gameObject);
            AddScore(10);
        }
    }

    public void AddScore(int _score)
    {
        _scoreTotal += _score;
        _scoreTotalText.text = _scoreTotal.ToString("D5");
    }
}
