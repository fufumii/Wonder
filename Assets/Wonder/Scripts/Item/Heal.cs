using UnityEngine;

public class Heal : MonoBehaviour
{
    [SerializeField] private int healAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.Heal(healAmount);
            }

            Destroy(gameObject);
        }
    }
}