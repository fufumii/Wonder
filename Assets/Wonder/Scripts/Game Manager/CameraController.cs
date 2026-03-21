using UnityEngine;

public class CameraController : MonoBehaviour
{
    [HideInInspector] public Vector3 shakeOffset;
    public Transform target;

    [Header("Follow Settings")]
    public float smoothTime = 0.2f;
    public Vector3 offset;

    private Vector3 velocity = Vector3.zero;

    [Header("Look Ahead")]
    public float lookAheadDistance = 2f;
    public float lookAheadSpeed = 3f;
    private float currentLookAhead;

    void LateUpdate()
{
    // 1. Tự tìm lại player nếu bị mất (An toàn cho chuyển cảnh)
    if (target == null)
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            target = p.transform;
        else
            return;
    }

    // 2. Tính toán Look Ahead (Nhìn xa về hướng di chuyển)
    Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
    float targetLookAhead = 0;
    if (rb != null)
    {
        targetLookAhead = Mathf.Sign(rb.velocity.x) * lookAheadDistance;
    }
    currentLookAhead = Mathf.Lerp(currentLookAhead, targetLookAhead, Time.deltaTime * lookAheadSpeed);

    // 3. Tính vị trí mục tiêu (Vị trí Player + Offset + LookAhead)
    Vector3 targetPos = target.position + offset + new Vector3(currentLookAhead, 0, 0);
    targetPos.z = transform.position.z; // Giữ nguyên Z của Camera (thường là -10)

    // 4. Di chuyển mượt (SmoothDamp)
    Vector3 smoothPos = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);

    // 5. CỘNG THÊM ĐỘ RUNG (Shake) vào kết quả cuối cùng
    transform.position = smoothPos + shakeOffset;
}
}