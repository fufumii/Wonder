using UnityEngine;

public class NPCAutoTalk : MonoBehaviour
{
    [Header("Dialogues")]
    public string firstMeetLine;
    public string[] otherDialogues;
    public string repeatLine;

    private NpcDetector detector;

    private bool hasTriggeredFirstMeet = false;
    private int dialogueIndex = 0;

    void Start()
    {
        detector = GetComponent<NpcDetector>();
    }

    void Update()
    {
        if (detector.playerInRange && !hasTriggeredFirstMeet)
        {
            hasTriggeredFirstMeet = true;
            ShowDialogue(new string[] { firstMeetLine });
        }

        if (detector.playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            Talk();
        }
    }

    void Talk()
    {
        if (dialogueIndex < otherDialogues.Length)
        {
            ShowDialogue(new string[] { otherDialogues[dialogueIndex] });
            dialogueIndex++;
        }
        else
        {
            ShowDialogue(new string[] { repeatLine });
        }
    }

    void ShowDialogue(string[] lines)
    {
        FindObjectOfType<DialogueManager>().StartDialogue(lines);
    }
}