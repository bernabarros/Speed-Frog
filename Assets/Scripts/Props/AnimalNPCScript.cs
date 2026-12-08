using UnityEngine;

public class AnimalNPCScript : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private SpriteRenderer head;
    [SerializeField] private Sprite[] heads;
    [SerializeField] private Color[] colors;
    [SerializeField] private Animator anim;
    private Color animalc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        head.sprite = heads[Random.Range(0, heads.Length)];
        animalc = colors[Random.Range(0, colors.Length)];
        body.color = animalc;
        head.color = animalc;
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics2D.OverlapCircle(transform.position, 0.5f, LayerMask.GetMask("Player")))
        {
            anim.SetBool("jump", true);
        }
        else
        {
            anim.SetBool("jump", false);
        }
    }
}
