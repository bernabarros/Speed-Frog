using UnityEngine;
using System.Collections;

public class WalkingEnemy : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;
    [SerializeField] private float waitTime = 1f;

    private SpriteRenderer self_r;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        self_r = GetComponent<SpriteRenderer>();
        StartCoroutine(WaitAndFlip());
    }

    private void Move(bool moveRight)
    {
        if (moveRight)
        {
            transform.position = Vector2.MoveTowards(transform.position, rightPoint.position, speed * Time.deltaTime);
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, leftPoint.position, speed * Time.deltaTime);
        }
    }

    private IEnumerator WaitAndFlip()
    {
        Transform target = null;
        while (true)
        {
            yield return new WaitForSeconds(waitTime);
            self_r.flipX = !self_r.flipX;

            if (self_r.flipX)
            {
                target = rightPoint;
            }
            else
            {
                target = leftPoint;
            }
            while ((Vector2)transform.position != (Vector2)target.position)
            {
                Move(self_r.flipX);
                yield return null;
            }
        }
    }
}
