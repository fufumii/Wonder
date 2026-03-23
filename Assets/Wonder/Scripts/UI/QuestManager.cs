using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public bool hiddenQuestStarted = false;
    public bool hiddenQuestCompleted = false;

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartHiddenQuest()
    {
        hiddenQuestStarted = true;
    }

    public void CompleteHiddenQuest()
    {
        hiddenQuestCompleted = true;
    }
}