using UnityEngine;

public class EnemyDamageDealer : MonoBehaviour
{
    [SerializeField] private int _enemyDamage = 1;
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(_enemyDamage);
        }
    }
}
