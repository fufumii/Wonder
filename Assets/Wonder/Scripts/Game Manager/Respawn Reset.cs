using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnReset : MonoBehaviour
{
    public void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}