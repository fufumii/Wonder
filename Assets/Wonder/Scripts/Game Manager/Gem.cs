using UnityEngine;
using UnityEngine.SceneManagement;

public class Gem : MonoBehaviour
{
    [SerializeField] private int scoreValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Score.Instance.AddScore(scoreValue);

            Destroy(gameObject);
        }
    }
}