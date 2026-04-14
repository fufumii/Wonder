using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("Invincible Settings")]
    [SerializeField] private float invincibleTime = 1.5f;
    private bool isInvincible;

    [Header("References")]
    [SerializeField] private HealthUI healthUI;
    private Animator animator;
    private Rigidbody2D rb;

    private int playerLayer;
    private int enemyLayer;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");

        // 1. Kiểm tra vị trí Checkpoint từ GameManager khi vừa vào Map
        if (GameManager.instance != null && GameManager.instance.hasCheckpoint)
        {
            transform.position = GameManager.instance.lastCheckpointPos;
        }

        // 2. Lấy máu từ GameManager
        if (GameManager.instance != null)
        {
            currentHealth = GameManager.instance.currentHealth;
            if (currentHealth <= 0) currentHealth = maxHealth;
        }
        else
        {
            currentHealth = maxHealth;
        }

        // 3. Cập nhật UI ban đầu
        if (healthUI == null) healthUI = FindObjectOfType<HealthUI>();
        if (healthUI != null) healthUI.UpdateHearts(currentHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || currentHealth <= 0) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        // Cập nhật máu sang GameManager để lưu trữ
        GameManager.instance.currentHealth = currentHealth;

        // Hiệu ứng Rung Camera và UI
        if (CameraShake.instance != null) CameraShake.instance.Shake(0.15f, 0.2f);
        if (healthUI != null) healthUI.UpdateHearts(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("hurt");
            StartCoroutine(InvincibleRoutine());
        }
    }

    private IEnumerator InvincibleRoutine()
    {
        isInvincible = true;
        // Xuyên qua quái khi bị thương
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);
        
        // Hiệu ứng chớp nháy (nếu anh có thể thêm sau)
        yield return new WaitForSeconds(invincibleTime);

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
        isInvincible = false;
    }

    // Trong PlayerHealth.cs
void Die()
{
    // 1. Kiểm tra xem có Checkpoint nào chưa
    if (GameManager.instance.hasCheckpoint)
    {
        transform.position = GameManager.instance.lastCheckpointPos;
    }
    else 
    {
        GameObject spawn = GameObject.FindWithTag("Spawn");
        if (spawn != null)
        {
            transform.position = spawn.transform.position;
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            return; 
        }
    }

    currentHealth = maxHealth;
    GameManager.instance.currentHealth = maxHealth;
    
    if (healthUI != null) healthUI.UpdateHearts(currentHealth);
    
    rb.velocity = Vector2.zero;
    
    CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
    if (cam != null) cam.ResetCameraX(transform.position.x);

    Debug.Log("Đã hồi sinh về điểm an toàn nhất!");
}

    private IEnumerator RespawnRoutine()
    {
        // 1. Khóa điều khiển và vật lý
        isInvincible = true;
        rb.velocity = Vector2.zero;
        rb.simulated = false; // Tạm thời tàng hình với vật lý
        animator.SetTrigger("hurt"); // Hoặc trigger "die" nếu anh có animation chết

        // 2. Chạy hiệu ứng Fade (Nếu có SceneChanger)
        if (SceneChanger.instance != null)
        {
            // Giả sử hàm này làm đen màn hình
            // SceneChanger.instance.FadeOut(); 
            yield return new WaitForSeconds(0.5f);
        }

        // 3. Hồi sinh về Checkpoint
        if (GameManager.instance.hasCheckpoint)
        {
            transform.position = GameManager.instance.lastCheckpointPos;
        }
        else
        {
            // Nếu chưa có checkpoint, load lại scene (cách này an toàn nhất)
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        // 4. Hồi máu và mở lại điều khiển
        currentHealth = maxHealth;
        GameManager.instance.currentHealth = maxHealth;
        if (healthUI != null) healthUI.UpdateHearts(currentHealth);
        
        rb.simulated = true;
        isInvincible = false;

        // 5. Mở lại màn hình (Nếu có SceneChanger)
        if (SceneChanger.instance != null)
        {
            // SceneChanger.instance.FadeIn();
        }

        Debug.Log("Đã hồi sinh mượt mà!");
    }

    // Hàm gọi từ bẫy hoặc vực thẳm
    public void Kill() => TakeDamage(maxHealth);

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        GameManager.instance.currentHealth = currentHealth;
        if (healthUI != null) healthUI.UpdateHearts(currentHealth);
    }
}