using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("Invincible")]
    [SerializeField] private float invincibleTime = 2f;

    private bool isInvincible;
    private Animator animator;
    private Collider2D playerCollider;

    private int playerLayer;
    private int enemyLayer;

    void Start()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;
        Debug.Log("Player Heal: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        animator.SetTrigger("hurt");

        StartCoroutine(Invincible());
    }

    IEnumerator Invincible()
    {
        isInvincible = true;

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

        yield return new WaitForSeconds(invincibleTime);

        yield return new WaitUntil(() => !IsInsideEnemy());

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);

        isInvincible = false;
    }

    bool IsInsideEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            playerCollider.bounds.center,
            playerCollider.bounds.size,
            0f,
            LayerMask.GetMask("Enemy")
        );

        return hits.Length > 0;
    }
    public void Kill()
    {
        currentHealth = 0;
        Die();
    }

    void Die()
    {
        PlayerRespawn respawn = GetComponent<PlayerRespawn>();

        if (respawn != null)
        {
            respawn.Respawn();  
            currentHealth = maxHealth;
        }
    }
    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        Debug.Log("Player Heal: " + currentHealth);
    }
}