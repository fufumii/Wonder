using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 3f;
    private int currentIndex = 0;
    private Rigidbody2D rb;
    public Vector2 Velocity { get; private set; }
    private Vector2 lastPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        lastPosition = rb.position;
    }

    private void FixedUpdate()
    {
        if (waypoints.Length == 0) return;
        Vector2 targetPos = waypoints[currentIndex].position;
        Vector2 nextPos = Vector2.MoveTowards(rb.position, targetPos, speed * Time.fixedDeltaTime);
        
        Velocity = (nextPos - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        if (Vector2.Distance(rb.position, targetPos) < 0.05f)
            currentIndex = (currentIndex + 1) % waypoints.Length;
    }
}