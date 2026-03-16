using UnityEngine;
using System.Collections;

public class BossDiveController : MonoBehaviour
{
    public Transform player;

    [Header("Arena")]
    public float groundY = 0f;
    public float leftWallX = -8f;
    public float rightWallX = 8f;

    [Header("Health")]
    public int maxHealth = 20;
    private int currentHealth;

    [Header("Movement")]
    public float flySpeed = 3f;
    public float diveSpeed = 12f;
    public float flyHeight = 4f;
    public float flyTime = 4f;
    public float flyRange = 3f;

    [Header("Phase")]
    private bool phase2 = false;

    [Header("Enemy Spawn")]
    public GameObject[] enemyTypes;
    public Transform[] spawnPoints;

    private int direction = 1;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    private bool isVulnerable = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        StartCoroutine(BossLoop());
    }

    IEnumerator BossLoop()
    {
        while (true)
        {
            yield return StartCoroutine(FlyAround());

            yield return StartCoroutine(DiveAttack());

            yield return StartCoroutine(VulnerableWindow());
        }
    }
    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    IEnumerator FlyAround()
    {
        float timer = flyTime;

        while (timer > 0)
        {
            Vector2 pos = transform.position;

            pos.x += direction * flySpeed * Time.deltaTime;

            pos.y = groundY + flyHeight;

            transform.position = pos;

            if (pos.x >= rightWallX)
            {
                direction = -1;
                Flip();
            }

            if (pos.x <= leftWallX)
            {
                direction = 1;
                Flip();
            }

            timer -= Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator DiveAttack()
    {
        rb.velocity = Vector2.zero;

        yield return new WaitForSeconds(0.5f);

        anim.SetTrigger("dive");

        Vector2 target = player.position;

        while (Vector2.Distance(transform.position, target) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target,
                diveSpeed * Time.deltaTime
            );

            yield return null;
        }

        anim.SetTrigger("land");

        yield return new WaitForSeconds(0.3f);

        yield return StartCoroutine(FlyUp());
    }

    IEnumerator FlyUp()
    {
        Vector2 target = new Vector2(transform.position.x, groundY + flyHeight);

        while (Vector2.Distance(transform.position, target) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target,
                flySpeed * Time.deltaTime
            );

            yield return null;
        }
    }
    IEnumerator VulnerableWindow()
    {
        isVulnerable = true;

        float delay = phase2 ? 1f : 2f;

        yield return new WaitForSeconds(delay);

        isVulnerable = false;

        if (phase2)
        {
            yield return StartCoroutine(SpawnEnemies());
        }
    }

    public void TakeDamage(int damage)
    {
        if (!isVulnerable) return;

        currentHealth -= damage;

        StartCoroutine(HitFlash());

        if (currentHealth <= maxHealth / 2 && !phase2)
        {
            StartCoroutine(EnterPhase2());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator HitFlash()
    {
        sr.color = Color.white;

        yield return new WaitForSeconds(0.1f);

        if (phase2)
            sr.color = new Color(1f, 0.6f, 0.6f);
        else
            sr.color = Color.white;
    }

    IEnumerator EnterPhase2()
    {
        phase2 = true;

        sr.color = new Color(1f, 0.6f, 0.6f);

        yield return new WaitForSeconds(2f);

        diveSpeed *= 1.5f;
    }
    IEnumerator SpawnEnemies()
    {
        int spawnCount = Random.Range(4, 7);

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject enemy = enemyTypes[Random.Range(0, enemyTypes.Length)];

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            Instantiate(enemy, spawnPoint.position, Quaternion.identity);

            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator FadeOut()
    {
        sr.color = new Color(1f, 0.3f, 0.3f);

        float fadeTime = 1.5f;
        float time = 0f;

        Color startColor = sr.color;

        while (time < fadeTime)
        {
            float alpha = Mathf.Lerp(1f, 0f, time / fadeTime);

            sr.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            time += Time.deltaTime;

            yield return null;
        }

        Destroy(gameObject);
    }

    void Die()
    {
        StopAllCoroutines();

        StartCoroutine(FadeOut());
    }
}