using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Player Settings")]
    public bool canDash = true;
    public int maxHealth = 3;
    public int currentHealth;
    public int score = 0;

    [Header("Checkpoint System")]
    public Vector2 lastCheckpointPos;
    public bool hasCheckpoint = false;
    private string checkpointSceneName; 

    public static event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded; 
            currentHealth = maxHealth;
        }
        else { Destroy(gameObject); }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (checkpointSceneName != scene.name)
        {
            hasCheckpoint = false; 
            Debug.Log("Map mới: " + scene.name + ". Đã reset Checkpoint cũ.");
        }
    }

    public void UpdateCheckpoint(Vector2 pos)
    {
        lastCheckpointPos = pos;
        hasCheckpoint = true;
        checkpointSceneName = SceneManager.GetActiveScene().name;
        Debug.Log("Checkpoint mới tại: " + pos + " trong Map: " + checkpointSceneName);
    }

    public void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
    }

    public void ResetAllData()
    {
        score = 0;
        hasCheckpoint = false;
        currentHealth = maxHealth;
        OnScoreChanged?.Invoke(score);
    }
}