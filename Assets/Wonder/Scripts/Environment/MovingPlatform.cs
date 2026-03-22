using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;

    int currentIndex = 0;

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            waypoints[currentIndex].position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, waypoints[currentIndex].position) < 0.02f)
        {
            currentIndex++;

            if (currentIndex >= waypoints.Length)
            {
                currentIndex = 0;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}