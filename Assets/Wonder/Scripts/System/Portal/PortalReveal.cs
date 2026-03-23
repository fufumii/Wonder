using UnityEngine;

public class PortalReveal : MonoBehaviour
{
    public SpriteRenderer portalRenderer;

    private void Start()
    {
        portalRenderer.enabled = false; // ẩn portal lúc đầu
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            portalRenderer.enabled = true; // hiện portal
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            portalRenderer.enabled = false; // ẩn lại
        }
    }
}