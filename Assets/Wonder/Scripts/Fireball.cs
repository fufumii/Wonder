using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;
    public int damage = 1;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Shoot(float direction)
    {
        rb.velocity = Vector2.zero;
        rb.velocity = new Vector2(direction * speed, 0);

        CancelInvoke();
        Invoke(nameof(Deactivate), lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        if (!collision.gameObject.CompareTag("Player"))
        {
            Deactivate();
        }
    }

    void Deactivate()
    {
        CancelInvoke();
        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        rb.velocity = Vector2.zero;
        CancelInvoke();
    }
}