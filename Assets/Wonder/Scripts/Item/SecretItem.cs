using UnityEngine;

public class SecretItem : MonoBehaviour
{
    public string itemID = "kho_ga";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("NHẶT ITEM: " + itemID);

            HiddenQuestManager.Instance.AddItem(itemID);

            Destroy(gameObject);
        }
    }
}