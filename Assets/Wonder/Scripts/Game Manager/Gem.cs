using UnityEngine;

public class Gem : MonoBehaviour
{
    [SerializeField] private int scoreValue = 1;
    [SerializeField] private GameObject floatingTextPrefab;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CollectGem();
        }
    }

    private void CollectGem()
    {
        // Cộng điểm
        if (GameManager.instance != null)
        {
            GameManager.instance.AddScore(scoreValue);
        }

        // Hiệu ứng chữ bay
        if (floatingTextPrefab != null)
        {
            GameObject ft = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);
            // Kiểm tra nếu component tồn tại mới gọi Setup
            if(ft.TryGetComponent<FloatingText>(out var floatingText))
            {
                floatingText.Setup(scoreValue);
            }
        }

        // Biến mất
        Destroy(gameObject);
    }
}