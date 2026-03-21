using UnityEngine;
using UnityEngine.Rendering.Universal; // Đảm bảo có dòng này
using DG.Tweening;

public class LightFlicker : MonoBehaviour
{
    private Light2D myLight;
    [SerializeField] private float minIntensity = 0.8f;
    [SerializeField] private float maxIntensity = 1.2f;
    [SerializeField] private float flickerDuration = 0.15f;

    void Awake()
    {
        myLight = GetComponent<Light2D>();
        if (myLight != null) StartFlicker();
    }

    void StartFlicker()
    {
        float targetIntensity = Random.Range(minIntensity, maxIntensity);

        // Cách sửa lỗi CS1929: Dùng DOTween.To để thay đổi giá trị intensity
        DOTween.To(() => myLight.intensity, x => myLight.intensity = x, targetIntensity, flickerDuration)
            .SetEase(Ease.InOutSine)
            .OnComplete(StartFlicker);
    }
}