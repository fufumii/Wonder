using UnityEngine;

public class NPCAutoTalk : MonoBehaviour
{
    [Header("NPC Info")]
    public string npcName = "NPC Tên Gì?"; // Thêm biến này để hiện tên

    [Header("Dialogue")]
    public string firstMeetLine;
    public string[] otherDialogues;
    public string repeatLine;

    [Header("After Quest Unlock")]
    public string noItemRepeatLine;
    public string[] completeDialogues;

    [Header("Hidden Quest")]
    public string questID = "secret_01";
    public string requiredItemID = "kho_ga";

    public AudioClip secretMusic;

    private NpcDetector detector;
    private bool hasAutoSpoken = false;
    private int dialogueIndex = 0;

    void Start()
    {
        detector = GetComponent<NpcDetector>();
    }

    void Update()
    {
        if (detector.playerInRange && !hasAutoSpoken)
        {

            hasAutoSpoken = true;
            ShowDialogue(new string[] { firstMeetLine });
        }

        if (detector.playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("Đã bấm phím F tại NPC: " + npcName);
            Talk();
        }
    }

    void Talk()
    {
        var quest = HiddenQuestManager.Instance;

        if (quest == null) {
            Debug.LogError("Chưa có HiddenQuestManager trong Scene");
            return;
        }

        if (quest.IsUnlocked(questID))
        {
            if (quest.IsCompleted(questID))
            {
                ShowDialogue(new string[] { repeatLine });
                return;
            }

            if (quest.HasItem(requiredItemID))
            {
                ShowDialogue(completeDialogues);
                quest.CompleteQuest(questID);

                var audio = FindObjectOfType<AudioManager>();
                if (audio != null && secretMusic != null)
                {
                    audio.PlayBGM(secretMusic);
                }
                return;
            }

            ShowDialogue(new string[] { noItemRepeatLine });
            return;
        }

        if (dialogueIndex < otherDialogues.Length)
        {
            ShowDialogue(new string[] { otherDialogues[dialogueIndex] });
            dialogueIndex++;

            if (dialogueIndex >= otherDialogues.Length)
            {
                quest.UnlockQuest(questID);
            }
        }
        else
        {
            ShowDialogue(new string[] { repeatLine });
        }
    }

    void ShowDialogue(string[] lines)
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(npcName, lines);
        }
    }
}