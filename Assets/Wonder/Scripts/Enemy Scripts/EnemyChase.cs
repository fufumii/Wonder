using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float speed = 2f;

    [Header("Detection Area")]
    [SerializeField] private float detectWidth = 5f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (PlayerInRange())
        {
            ChasePlayer();
        }
        else
        {
            StopChase();
        }
    }

    bool PlayerInRange()
    {
        {
            float distance = Vector2.Distance(player.position, transform.position);
            return distance <= detectWidth;
        }
    }

    void ChasePlayer()
    {
        float direction = Mathf.Sign(player.position.x - transform.position.x);

        rb.velocity = new Vector2(direction * speed, rb.velocity.y);

        animator.SetBool("isMoving", true);

        if (direction > 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

    void StopChase()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);

        animator.SetBool("isMoving", false);
    }
}