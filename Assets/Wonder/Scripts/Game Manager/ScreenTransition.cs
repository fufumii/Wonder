using UnityEngine;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private string nextScene;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Kiểm tra an toàn xem có SceneChanger trong game chưa
            if (SceneChanger.instance != null)
            {
                SceneChanger.instance.LoadNextLevel(nextScene);
            }
            else
            {
                // Nếu chưa có (phòng hờ lỗi), thì vẫn load kiểu cũ để game không kẹt
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
            }
        }
    }
}