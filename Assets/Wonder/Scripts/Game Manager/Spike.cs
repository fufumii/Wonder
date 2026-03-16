using UnityEngine;

public class Spike : MonoBehaviour
{
    public int damage = 1;
    public float knockbackForce = 8f;
    public float knockbackUp = 4f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

            if (player != null)
            {
                player.TakeDamage(damage);
            }

            if (rb != null)
            {
                // xác định hướng từ spike -> player
                float direction = collision.transform.position.x - transform.position.x;

                Vector2 knockback = new Vector2(direction * knockbackForce, knockbackUp);

                rb.velocity = knockback;
            }
        }
    }
}