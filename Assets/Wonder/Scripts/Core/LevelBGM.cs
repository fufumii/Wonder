using UnityEngine;

public class LevelBGM : MonoBehaviour
{
    public AudioClip bgm;

    void Start()
    {
        AudioManager.Instance.PlayBGM(bgm);
    }
}