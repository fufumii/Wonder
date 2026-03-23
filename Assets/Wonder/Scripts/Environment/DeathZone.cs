using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.Kill();
            }
            else
            {
                GameObject spawn = GameObject.Find("SpawnPoint");
                if (spawn != null) other.transform.position = spawn.transform.position;
            }
        }
    }
}