using UnityEngine;

public class EnemyDive : MonoBehaviour
{
    [SerializeField] private float diveSpeed = 8f;

    [Header("Detection Area")]
    [SerializeField] private float detectWidth = 4f;
    [SerializeField] private float detectHeight = 6f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    private bool hasDived;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!hasDived && PlayerInRange())
        {
            StartDive();
        }
    }

    bool PlayerInRange()
    {
        float dx = Mathf.Abs(player.position.x - transform.position.x);
        float dy = player.position.y - transform.position.y;

        return dx <= detectWidth && dy < 0 && Mathf.Abs(dy) <= detectHeight;
    }

    void StartDive()
    {
        hasDived = true;

        Vector2 direction = (player.position - transform.position).normalized;

        rb.velocity = direction * diveSpeed;

        animator.SetTrigger("dive");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}