using UnityEngine;
using TMPro;
using DG.Tweening; // 👈 Nhớ dùng DOTween ở đây

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int displayedScore = 0;

    private void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện thay đổi điểm từ GameManager
        GameManager.OnScoreChanged += UpdateScoreDisplay;
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi không dùng nữa để tránh lỗi bộ nhớ
        GameManager.OnScoreChanged -= UpdateScoreDisplay;
    }

    void UpdateScoreDisplay(int newScore)
    {
        // Hiệu ứng chạy số tăng dần từ giá trị cũ lên giá trị mới
        DOTween.To(() => displayedScore, x => displayedScore = x, newScore, 0.5f)
              // Thay vì chỉ hiện mỗi số, mình cộng thêm chuỗi "Score: " phía trước
        .OnUpdate(() => scoreText.text = "Score: " + displayedScore.ToString());

        // Hiệu ứng nảy số (Punch)
        scoreText.transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0), 0.2f);
       // Dùng DOColor thay vì DOFaceColor
        scoreText.DOColor(Color.yellow, 0.1f).OnComplete(() => scoreText.DOColor(Color.white, 0.2f));
    }
}