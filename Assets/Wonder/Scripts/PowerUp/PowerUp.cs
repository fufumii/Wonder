using UnityEngine;

public class PowerUp : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.canDash = true;
                Debug.Log("Đã mở khóa Dash thành công!");
            }

            Destroy(gameObject);
        }
    }
}