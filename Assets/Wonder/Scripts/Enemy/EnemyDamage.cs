using System.Collections;
using UnityEngine;
public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float knockbackForce = 5f; // Lực đẩy

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);

                // Tính toán hướng đẩy
                // Nếu quái bên trái Player -> Đẩy sang phải (1)
                // Nếu quái bên phải Player -> Đẩy sang trái (-1)
                float direction = (collision.transform.position.x < transform.position.x) ? -1 : 1;
                
                // Gọi hàm Knockback bên Player
                collision.gameObject.GetComponent<PlayerController>().Knockback(direction, knockbackForce);
            }
        }
    }
}