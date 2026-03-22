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

        if (player != null)
        {
            player.TakeDamage(1);

            // 👉 ĐẨY PLAYER RA KHỎI GAI (QUAN TRỌNG)
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(-rb.velocity.x, 5f);
            }
        }
    }
}
}