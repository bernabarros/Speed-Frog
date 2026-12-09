using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    [SerializeField] private int _maxHealth = 2;
    [SerializeField] private ScoreSystem _scoreSystem;
    private int _currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentHealth = _maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;

        if(_currentHealth <= 0)
        {
            EnemyDeath();
        }
    }

    public void EnemyDeath()
    {
        _scoreSystem.AddScore(20);
        Destroy(gameObject);
    }
}
