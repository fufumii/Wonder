using UnityEngine;

public class NPCAutoTalk : MonoBehaviour
{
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
        // 🧍 Auto talk khi vào range
        if (detector.playerInRange && !hasAutoSpoken)
        {
            hasAutoSpoken = true;
            ShowDialogue(new string[] { firstMeetLine });
        }

        // 💬 Nhấn F để nói chuyện
        if (detector.playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            Talk();
        }
    }

    void Talk()
    {
        var quest = HiddenQuestManager.Instance;

        // 🎯 Nếu quest đã unlock
        if (quest.IsUnlocked(questID))
        {
            // 🎉 Nếu đã complete rồi → nói bình thường
            if (quest.IsCompleted(questID))
            {
                ShowDialogue(new string[] { repeatLine });
                return;
            }

            // ✅ Có item → complete quest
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

            // ❌ Không có item → lặp câu riêng
            ShowDialogue(new string[] { noItemRepeatLine });
            return;
        }

        // 🧩 Dialogue bình thường trước khi unlock quest
        if (dialogueIndex < otherDialogues.Length)
        {
            ShowDialogue(new string[] { otherDialogues[dialogueIndex] });
            dialogueIndex++;

            // 🔓 Unlock quest khi hết thoại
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
        DialogueManager.Instance.StartDialogue(lines);
    }
}