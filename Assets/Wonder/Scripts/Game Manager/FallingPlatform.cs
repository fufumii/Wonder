using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    Rigidbody2D rb;
    Vector3 startPosition;

    public float fallDelay = 0.5f;
    public float respawnTime = 2f;

    bool isFalling = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        startPosition = transform.position;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void OnEnable()
    {
        ResetPlatform();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isFalling)
        {
            isFalling = true;
            StartCoroutine(Fall());
        }
    }

    IEnumerator Fall()
    {
        yield return new WaitForSeconds(fallDelay);

        rb.bodyType = RigidbodyType2D.Dynamic;

        yield return new WaitForSeconds(respawnTime);

        ResetPlatform();
    }

    void ResetPlatform()
    {
        StopAllCoroutines();
        isFalling = false;

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;

        transform.position = startPosition;
        transform.rotation = Quaternion.identity;

        rb.bodyType = RigidbodyType2D.Kinematic;
    }
}