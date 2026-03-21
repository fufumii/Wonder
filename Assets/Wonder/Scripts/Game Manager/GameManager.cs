using UnityEngine;
using System; // 👈 Nhớ thêm cái này để dùng Action

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Player Abilities")]
    public bool canDash = false;

    [Header("Player Stats")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Score System")]
    public int score = 0;
    // Tạo một sự kiện để báo cho UI biết điểm đã thay đổi
    public static event Action<int> OnScoreChanged;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (currentHealth <= 0)
            {
                currentHealth = maxHealth;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Hàm này để anh gọi từ các Script khác (ví dụ: Gem.cs, Enemy.cs)
    public void AddScore(int amount)
    {
        score += amount;
        // Bắn tín hiệu: "Điểm mới là [score] nè, UI cập nhật đi!"
        OnScoreChanged?.Invoke(score);
    }
}