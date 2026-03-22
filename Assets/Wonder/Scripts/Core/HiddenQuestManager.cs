using System.Collections.Generic;
using UnityEngine;

public class HiddenQuestManager : MonoBehaviour
{
    public static HiddenQuestManager Instance;

    private HashSet<string> unlockedQuests = new();
    private HashSet<string> completedQuests = new();
    private HashSet<string> items = new();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void UnlockQuest(string id) => unlockedQuests.Add(id);
    public bool IsUnlocked(string id) => unlockedQuests.Contains(id);

    public void CompleteQuest(string id) => completedQuests.Add(id);
    public bool IsCompleted(string id) => completedQuests.Contains(id);

    public void AddItem(string id) => items.Add(id);
    public bool HasItem(string id) => items.Contains(id);
}