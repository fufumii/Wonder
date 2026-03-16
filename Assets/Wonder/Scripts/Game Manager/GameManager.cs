using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool canDash = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}