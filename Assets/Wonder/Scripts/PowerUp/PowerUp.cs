using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public PowerUpType powerType;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerPowerUp player = collision.GetComponent<PlayerPowerUp>();

            if (player != null)
            {
                GameManager.instance.canDash = true;
            }

            Destroy(gameObject);
        }
    }
}