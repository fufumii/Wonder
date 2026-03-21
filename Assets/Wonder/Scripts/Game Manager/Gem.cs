using UnityEngine;

public class Gem : MonoBehaviour
{
    [SerializeField] private int scoreValue = 1;
    [SerializeField] private GameObject floatingTextPrefab;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Gọi hàm AddScore từ GameManager (nhớ dùng chữ instance viết thường như code của anh)
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore(scoreValue);
            }// Trong Gem.cs

            GameObject ft = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);
            ft.GetComponent<FloatingText>().Setup(scoreValue);
            // 2. (Tùy chọn) Tạo Floating Text tại vị trí của viên Gem trước khi biến mất
            // Em sẽ hướng dẫn phần này sau nếu anh cần nhé!

            Destroy(gameObject);
        }
    }
}