using System.Collections.Generic;
using UnityEngine;

public class FireballPool : MonoBehaviour
{
    public static FireballPool Instance;

    public List<GameObject> fireballPool;

    void Awake()
    {
        Instance = this;
    }

    public GameObject GetFireball()
    {
        foreach (GameObject fb in fireballPool)
        {
            if (!fb.activeInHierarchy)
            {
                fb.SetActive(true);
                return fb;
            }
        }

        return null;
    }
}