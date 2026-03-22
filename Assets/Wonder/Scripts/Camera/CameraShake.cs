using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;

    private Transform camTransform; // 👉 THÊM DÒNG NÀY (Để máy biết camTransform là gì)
    private Coroutine lowHpRoutine;  // 👉 THÊM DÒNG NÀY (Để quản lý rung khi máu thấp)

    void Awake()
    {
        if (instance == null) instance = this;
        
        // Tự động lấy Transform của chính cái Camera này
        camTransform = GetComponent<Transform>(); 
    }

    public void Shake(float duration, float magnitude)
    {
        // Kiểm tra an toàn, nếu chưa có thì lấy tạm Main Camera
        if (camTransform == null) camTransform = transform;
        StartCoroutine(DoShake(duration, magnitude));
    }

    IEnumerator DoShake(float duration, float magnitude)
{
    CameraController camController = GetComponent<CameraController>();
    float elapsed = 0.0f;

    while (elapsed < duration)
    {
        if (camController == null) yield break;

        // Tính toán độ rung nhẹ hơn (giảm magnitude xuống nếu thấy mạnh quá)
        float x = Random.Range(-1f, 1f) * magnitude;
        float y = Random.Range(-1f, 1f) * magnitude;

        // Gán vào offset thay vì vị trí thật của Camera
        camController.shakeOffset = new Vector3(x, y, 0);

        elapsed += Time.deltaTime;
        yield return null;
    }

    // Quan trọng: Trả về 0 để Camera quay lại đúng tâm Player
    camController.shakeOffset = Vector3.zero;
}

    public void StartLowHP()
    {
        if (lowHpRoutine == null)
            lowHpRoutine = StartCoroutine(LowHPShake());
    }

    public void StopLowHP()
    {
        if (lowHpRoutine != null)
        {
            StopCoroutine(lowHpRoutine);
            lowHpRoutine = null;

            // Reset offset về 0
            if(GetComponent<CameraController>() != null)
                GetComponent<CameraController>().shakeOffset = Vector3.zero;
        }
    }

    IEnumerator LowHPShake()
    {
        CameraController camController = GetComponent<CameraController>();

        while (true)
        {
            if (camController == null) yield break;

            float x = Random.Range(-0.03f, 0.03f);
            float y = Random.Range(-0.03f, 0.03f);

            camController.shakeOffset = new Vector3(x, y, 0);

            yield return new WaitForSeconds(0.05f);
        }
    }
}