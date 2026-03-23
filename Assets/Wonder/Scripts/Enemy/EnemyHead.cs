using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    public GameObject enemy;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();

            if (playerRb.velocity.y < 0)
            {
                Destroy(enemy);
                playerRb.velocity = new Vector2(playerRb.velocity.x, 3f);
            }
        }
    }
}