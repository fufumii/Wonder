using System.Collections;
using UnityEngine;

public class RevealRoom : MonoBehaviour
{
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StopAllCoroutines();
            StartCoroutine(FadeOut());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StopAllCoroutines();
            StartCoroutine(FadeIn());
        }
    }

    IEnumerator FadeOut()
    {
        float time = 0;

        while (sr.color.a > 0)
        {
            time += Time.deltaTime;
            sr.color = new Color(1, 1, 1, 1 - time);
            yield return null;
        }
    }

    IEnumerator FadeIn()
    {
        float time = 0;

        while (sr.color.a < 1)
        {
            time += Time.deltaTime;
            sr.color = new Color(1, 1, 1, time);
            yield return null;
        }
    }
}