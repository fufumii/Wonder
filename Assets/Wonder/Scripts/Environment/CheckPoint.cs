using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Lưu vị trí vào GameManager ngay lập tức
            GameManager.instance.UpdateCheckpoint(transform.position);
            Debug.Log("Đã lưu Checkpoint tại: " + transform.position);
            
            // Có thể thêm hiệu ứng đổi màu cờ ở đây cho đẹp anh nhé
        }
    }
}