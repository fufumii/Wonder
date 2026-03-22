using System.Collections;
using UnityEngine;
using DG.Tweening; // 👈 Thêm dòng này nè anh!

public class FallingPlatform : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    [Header("Settings")]
    public float fallDelay = 0.5f;
    public float respawnTime = 2f;
    
    private bool isFalling = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        // Lấy vị trí ngay tại Awake để đảm bảo không bị (0,0,0)
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Start()
    {
        // Thêm vào trước khi rb.bodyType = Dynamic
        transform.DOShakePosition(fallDelay, 0.1f, 10, 90);
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra xem Player có nhảy lên từ phía trên không (tùy chọn)
        if (collision.gameObject.CompareTag("Player") && !isFalling)
        {
            // Kiểm tra hướng va chạm để tránh việc chạm cạnh bên cũng rơi
            if (collision.contacts[0].normal.y < -0.5f) 
            {
                isFalling = true;
                StartCoroutine(FallRoutine());
            }
        }
    }

    IEnumerator FallRoutine()
{
    // 1. Rung lắc nhẹ để cảnh báo (Sử dụng DOTween)
    // Tham số: (thời gian rung, sức mạnh rung, độ nhạy, góc)
    transform.DOShakePosition(fallDelay, 0.1f, 20, 90);

    yield return new WaitForSeconds(fallDelay);

    // 2. Bắt đầu rơi
    rb.bodyType = RigidbodyType2D.Dynamic;
    
    yield return new WaitForSeconds(1.5f); 
    
    SetPlatformVisual(false);

    yield return new WaitForSeconds(respawnTime);

    ResetPlatform();
}

    void ResetPlatform()
    {
        StopAllCoroutines();
        isFalling = false;

        // Reset vật lý
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Reset vị trí về đúng chỗ cũ
        transform.position = startPosition;
        transform.rotation = startRotation;

        // Hiện lại platform
        SetPlatformVisual(true);
    }

    void SetPlatformVisual(bool visible)
    {
        if(spriteRenderer) spriteRenderer.enabled = visible;
        if(col) col.enabled = visible;
    }
}