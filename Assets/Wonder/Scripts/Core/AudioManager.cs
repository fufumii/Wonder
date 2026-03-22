using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource bgmSource;
    private AudioClip currentClip;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (currentClip == clip) return;

        currentClip = clip;
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }
}