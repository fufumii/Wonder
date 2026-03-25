using UnityEngine;

public class SecretItem : MonoBehaviour
{
    public string itemID = "kho_ga";

    private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        // Dùng GetInstance() để đảm bảo luôn có Manager
        HiddenQuestManager.GetInstance().AddItem("kho_ga"); 
        
        Debug.Log("Đã nhặt đồ thành công!");
        Destroy(gameObject); 
    }
}
}