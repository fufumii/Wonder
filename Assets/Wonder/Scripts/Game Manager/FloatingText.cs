using UnityEngine;
using TMPro;
using DG.Tweening;

public class FloatingText : MonoBehaviour
{
    private TextMeshPro textMesh;

    public void Setup(int amount)
    {
        // Thay vì dùng Awake, mình lấy nó trực tiếp ở đây cho chắc ăn
        textMesh = GetComponent<TextMeshPro>();

        if (textMesh != null)
        {
            textMesh.text = "+" + amount;
            
            // Hiệu ứng bay lên
            transform.DOMoveY(transform.position.y + 1f, 0.8f);
            
            // Hiệu ứng mờ dần và biến mất
            textMesh.DOFade(0, 0.8f).OnComplete(() => Destroy(gameObject));
        }
        else
        {
            Debug.LogError("Chưa tìm thấy thành phần TextMeshPro trên Prefab FloatingScore!");
            // Nếu lỗi thì vẫn phải xóa nó đi để tránh rác Scene
            Destroy(gameObject); 
        }
    }
}