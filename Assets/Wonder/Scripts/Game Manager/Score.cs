using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score Instance;

    private int score;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }
}