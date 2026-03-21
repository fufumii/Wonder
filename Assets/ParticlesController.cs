using UnityEngine;
using DG.Tweening; // Để làm đèn lập lòe luôn

public class ParticlesController : MonoBehaviour
{
    [Header("Movement Dust")]
    [SerializeField] private ParticleSystem movementParticle;
    [SerializeField] private float dustStepDistance = 0.5f; // Khoảng cách di chuyển để tạo 1 cụm bụi
    [SerializeField] private float minVelocity = 0.1f;

    [Header("Fall Dust")]
    [SerializeField] private ParticleSystem fallParticle;

    [Header("References")]
    [SerializeField] private Rigidbody2D playerRb;
    
    private bool isOnGround;
    private Vector2 lastPosition;
    private float distanceTravelled;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        HandleMovementDust();
    }

    private void HandleMovementDust()
    {
        // Chỉ tạo bụi nếu đang ở trên đất và đang chạy nhanh
        if (isOnGround && Mathf.Abs(playerRb.velocity.x) > minVelocity)
        {
            // Tính quãng đường thực tế đã đi thay vì dùng thời gian (Counter)
            // Điều này giúp chạy nhanh thì bụi ra nhiều, chạy chậm bụi ra ít
            float distanceThisFrame = Vector2.Distance(transform.position, lastPosition);
            distanceTravelled += distanceThisFrame;

            if (distanceTravelled >= dustStepDistance)
            {
                movementParticle.Play();
                distanceTravelled = 0;
            }
        }
        
        lastPosition = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isOnGround = true;
            fallParticle.Play();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isOnGround = false;
        }
    }
}