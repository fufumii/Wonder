using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("Invincible")]
    [SerializeField] private float invincibleTime = 2f;

    [SerializeField] private HealthUI healthUI;

    private bool isInvincible;
    private Animator animator;
    private Collider2D playerCollider;

    private int playerLayer;
    private int enemyLayer;
    private SceneChanger sceneChanger;

    void Start()
    {
        sceneChanger = FindObjectOfType<SceneChanger>(); 

        if (sceneChanger == null)
        {
            Debug.LogWarning("Anh ơi, không tìm thấy SceneChanger nào trong Game cả!");
        }
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");

        // Lấy máu từ GameManager
        currentHealth = GameManager.instance.currentHealth;

        // Nếu lỗi data thì reset
        if (currentHealth <= 0)
            currentHealth = maxHealth;

        if (healthUI == null)
            healthUI = FindObjectOfType<HealthUI>();

        healthUI.UpdateHearts(currentHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        isInvincible = true;

        int oldHealth = currentHealth;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log("Player HP: " + currentHealth);

        int lostHeartIndex = oldHealth - 1;

        if (healthUI != null && lostHeartIndex >= 0 && lostHeartIndex < maxHealth)
        {
            healthUI.AnimateDamage(lostHeartIndex);
        }

        // Update UI
        if (healthUI != null)
        {
            healthUI.UpdateHearts(currentHealth);
        }

        // PlayerHealth.cs dòng 71
if (CameraShake.instance != null) 
{
    CameraShake.instance.Shake(0.2f, 0.2f);
}
else 
{
    Debug.LogWarning("Anh ơi, quên chưa gắn Script CameraShake vào Camera kìa!");
}

        GameManager.instance.currentHealth = currentHealth;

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
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

        yield return new WaitForSeconds(invincibleTime);

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);

        isInvincible = false;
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
        // 1. Chạy hiệu ứng chuyển cảnh (Fade Out)
        if (SceneChanger.instance != null)
        {
            // Gọi Fade Out nhưng không chuyển cảnh (anh có thể tạo thêm hàm này)
            // Hoặc đơn giản là load lại chính Scene hiện tại để reset toàn bộ quái
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            SceneChanger.instance.LoadNextLevel(currentScene);
        }
        else
        {
            // Nếu không dùng chuyển cảnh thì dùng logic cũ của anh
            respawn.Respawn();
            currentHealth = maxHealth;
            GameManager.instance.currentHealth = currentHealth;

            if (healthUI != null)
            {
                healthUI.ResetAllHearts();
                healthUI.UpdateHearts(currentHealth);
            }
            isInvincible = false;
        }
    }
}

    public void Heal(int amount)
    {
        int oldHealth = currentHealth;

        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        Debug.Log("Player Heal: " + currentHealth);

        // Animate hồi máu
        for (int i = oldHealth; i < currentHealth; i++)
        {
            if (healthUI != null)
                healthUI.AnimateHeal(i);
        }

        // Update UI
        if (healthUI != null)
            healthUI.UpdateHearts(currentHealth);

        // Sync GameManager
        GameManager.instance.currentHealth = currentHealth;
    }
}