using UnityEngine;
using TMPro;
using DG.Tweening; 

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int displayedScore = 0;
    private Vector3 originalScale; 
    private Color originalColor;   

    private void Start()
    {
        originalScale = scoreText.transform.localScale;
        originalColor = scoreText.color;
    }

    private void OnEnable()
    {
        GameManager.OnScoreChanged += UpdateScoreDisplay;
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= UpdateScoreDisplay;
    }

    void UpdateScoreDisplay(int newScore)
    {
        scoreText.transform.DOKill(); 
        scoreText.DOKill(); 

        scoreText.transform.localScale = originalScale;
        scoreText.color = originalColor;

        DOTween.To(() => displayedScore, x => displayedScore = x, newScore, 0.5f)
        .OnUpdate(() => scoreText.text = "Score: " + displayedScore.ToString());

        scoreText.transform.DOPunchScale(new Vector3(0.3f, 0.3f, 0), 0.2f, 5, 1);
        
        scoreText.DOColor(Color.yellow, 0.1f)
            .OnComplete(() => scoreText.DOColor(originalColor, 0.2f)); 
    }
}