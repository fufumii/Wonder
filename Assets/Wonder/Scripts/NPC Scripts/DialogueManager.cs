using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public void StartDialogue(string[] lines)
    {
        foreach (string line in lines)
        {
            Debug.Log(line);
        }
    }
}