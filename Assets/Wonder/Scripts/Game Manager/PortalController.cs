using System.Collections;
using UnityEngine;
using DG.Tweening;

public class PortalController : MonoBehaviour
{
    [Header("Settings")]
    public Transform destination;      // Kéo Portal đích vào đây
    public float transitionTime = 0.4f; // Thời gian hút và thả (nên để 0.3 - 0.5s)
    
    private static bool isGlobalTeleporting = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isGlobalTeleporting && destination != null)
        {
            // Kiểm tra khoảng cách để chắc chắn Player chạm đủ sâu vào tâm cổng
            if (Vector2.Distance(collision.transform.position, transform.position) < 0.6f)
            {
                StartCoroutine(TeleportSequence(collision.gameObject));
            }
        }
    }

    IEnumerator TeleportSequence(GameObject player)
    {
        isGlobalTeleporting = true;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        
        if (rb != null) {
            rb.velocity = Vector2.zero;
        }

        player.transform.DOMove(transform.position, transitionTime).SetEase(Ease.InBack);
        player.transform.DORotate(new Vector3(0, 0, 360), transitionTime, RotateMode.FastBeyond360);
        player.transform.DOScale(Vector3.zero, transitionTime).SetEase(Ease.InBack);

        yield return new WaitForSeconds(transitionTime + 0.1f);

        player.transform.position = destination.position;
        player.transform.rotation = Quaternion.identity;

        player.transform.DOScale(Vector3.one, transitionTime).SetEase(Ease.OutBack);
        
        yield return new WaitForSeconds(transitionTime);

        if (rb != null) rb.simulated = true;
        
        yield return new WaitForSeconds(0.2f);
        isGlobalTeleporting = false;
    }
}