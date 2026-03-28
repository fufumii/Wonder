using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HealthUI : MonoBehaviour
{
    [Header("Hearts")]
    public Image[] hearts;

    [Header("Effect")]
    [SerializeField] float pulseSpeed = 2f;
    [SerializeField] float pulseAmount = 0.05f;

    void Update()
{
    int activeHearts = CountActiveHearts();

    if (activeHearts == 1)
    {
        float alpha = 0.5f + Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.5f; // tốc độ nhấp nháy

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i].color.a > 0.5f) // chỉ áp dụng cho tim đang còn
            {
                hearts[i].color = new Color(1, 1, 1, alpha);
            }
        }
    }
    else
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i].color.a > 0.5f)
            {
                hearts[i].color = new Color(1, 1, 1, 1);
            }
        }
    }
}

    public void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].color = new Color(1, 1, 1, 1);
                hearts[i].transform.localScale = Vector3.one;
                hearts[i].transform.localPosition = Vector3.zero;
            }
            else
            {
                hearts[i].color = new Color(1, 1, 1, 0);
            }
        }
    }

    public void AnimateDamage(int index)
    {
        StartCoroutine(DamageEffect(hearts[index]));
    }

    IEnumerator DamageEffect(Image img)
    {
        Transform t = img.transform;

        Vector3 originalScale = Vector3.one;
        Vector3 startPos = Vector3.zero;

        t.localScale = originalScale * 1.3f;
        yield return new WaitForSeconds(0.15f);

        float duration = 0.4f;
        float time = 0;

        while (time < duration)
        {
            float progress = time / duration;

            float fall = 60f * progress * progress;

            t.localPosition = startPos + Vector3.down * fall;
            img.color = new Color(1, 1, 1, 1 - progress);

            time += Time.deltaTime;
            yield return null;
        }

        img.color = new Color(1, 1, 1, 0);
        t.localScale = originalScale;
        t.localPosition = startPos;
    }

    public void AnimateHeal(int index)
    {
        StartCoroutine(HealEffect(hearts[index]));
    }
    public void ResetAllHearts()
{
    StopAllCoroutines(); 

    for (int i = 0; i < hearts.Length; i++)
    {
        hearts[i].color = new Color(1, 1, 1, 1);
        hearts[i].transform.localScale = Vector3.one;
        hearts[i].transform.localPosition = Vector3.zero;
    }
}

    IEnumerator HealEffect(Image img)
    {
        Transform t = img.transform;

        Vector3 originalScale = Vector3.one;

        img.color = new Color(1, 1, 1, 1);

        t.localScale = originalScale * 1.4f;

        float duration = 0.3f;
        float time = 0;

        while (time < duration)
        {
            float progress = time / duration;

            float scale = Mathf.Lerp(1.4f, 1f, progress);
            t.localScale = new Vector3(scale, scale, 1);

            time += Time.deltaTime;
            yield return null;
        }

        t.localScale = originalScale;
    }

    int CountActiveHearts()
{
    if (hearts == null) return 0; 

    int count = 0;
    foreach (var h in hearts)
    {
        if (h != null && h.color.a > 0.5f) 
        {
            count++;
        }
    }
    return count;
}
}