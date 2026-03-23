using UnityEngine;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartDialogue(string[] lines)
    {
        StopAllCoroutines();
        StartCoroutine(ShowDialogue(lines));
    }

    IEnumerator ShowDialogue(string[] lines)
    {
        foreach (string line in lines)
        {
            Debug.Log(line);
            yield return new WaitForSeconds(2f);
        }
    }
}