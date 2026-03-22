using UnityEngine;
using UnityEngine.UI;

public class ScrollBG : MonoBehaviour
{
    public RawImage img;
    public float xSpeed, ySpeed;

    void Update()
    {
        // Thay đổi tọa độ UV Rect để tạo hiệu ứng trôi mà không di chuyển Object
        img.uvRect = new Rect(img.uvRect.position + new Vector2(xSpeed, ySpeed) * Time.deltaTime, img.uvRect.size);
    }
}