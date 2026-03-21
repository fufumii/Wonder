using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu anh dùng TextMeshPro
using UnityEngine.SceneManagement;

public class SimpleMenu : MonoBehaviour
{
    [Header("Menu Elements")]
    public RectTransform[] menuOptions; // Kéo 3 chữ Play, Settings, Quit vào đây
    public RectTransform diamondLeft;
    public RectTransform diamondRight;

    [Header("Settings")]
    public float rotationSpeed = 150f;
    public float offset = 100f; // Khoảng cách từ tâm chữ ra kim cương
    
    private int selectedIndex = 0;
    public SceneChanger sceneChanger;

    void Update()
    {
        // 1. Nhận lệnh từ bàn phím
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            selectedIndex--;
            if (selectedIndex < 0) selectedIndex = menuOptions.Length - 1;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            selectedIndex++;
            if (selectedIndex >= menuOptions.Length) selectedIndex = 0;
        }

        // 2. Cập nhật vị trí và xoay kim cương
        UpdateDiamonds();

        // 3. Hiệu ứng nhấp nháy màu cho chữ đang chọn
        UpdateTextEffects();

        // 4. Xác nhận chọn
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            ExecuteSelection();
        }
    }

    void UpdateDiamonds()
{
    Vector3 targetPos = menuOptions[selectedIndex].position;
    
    // Vị trí đích bên trái và bên phải
    Vector3 targetLeft = new Vector3(targetPos.x - offset, targetPos.y, targetPos.z);
    Vector3 targetRight = new Vector3(targetPos.x + offset, targetPos.y, targetPos.z);

    // Dùng Lerp để lướt đi (số 10f là tốc độ lướt, anh có thể chỉnh)
    diamondLeft.position = Vector3.Lerp(diamondLeft.position, targetLeft, 10f * Time.deltaTime);
    diamondRight.position = Vector3.Lerp(diamondRight.position, targetRight, 10f * Time.deltaTime);

    // Xoay ngang (Y)
    diamondLeft.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    diamondRight.Rotate(0, -rotationSpeed * Time.deltaTime, 0);
}

    void UpdateTextEffects()
    {
        for (int i = 0; i < menuOptions.Length; i++)
        {
            TextMeshProUGUI txt = menuOptions[i].GetComponent<TextMeshProUGUI>();
            if (i == selectedIndex)
            {
                // Chữ đang chọn: Nhấp nháy màu vàng/trắng
                float lerp = Mathf.PingPong(Time.time * 5, 1);
                txt.color = Color.Lerp(Color.white, Color.yellow, lerp);
            }
            else
            {
                // Chữ không chọn: Màu xám hoặc trắng mờ
                txt.color = new Color(0.7f, 0.7f, 0.7f); 
            }
        }
    }
public void PlayGame()
{
    // Thay vì dùng: SceneManager.LoadScene("Level1");
    // Anh dùng dòng này để gọi hiệu ứng Fade:
    if (SceneChanger.instance != null)
    {
        SceneChanger.instance.LoadNextLevel("Level1"); // Thay "Level1" bằng tên Scene của anh
    }
    else
    {
        // Phòng hờ nếu quên chưa kéo SceneChanger vào Game
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
    }
}
    public void OnPlayButton()
{
    // Gọi thẳng qua Instance, không cần kéo thả gì cả
    SceneChanger.instance.LoadNextLevel("Level1");
}
// Thêm hàm này vào trong class SimpleMenu
private void ExecuteSelection()
{
    // Giả sử lựa chọn đầu tiên (index 0) là nút Play
    // Anh kiểm tra xem biến menuIndex hoặc cách anh chọn item là gì nhé
    
    Debug.Log("Dang thuc thi lua chon!");

    if (SceneChanger.instance != null)
    {
        // Gọi SceneChanger để chạy hiệu ứng Fade rồi mới qua Map
        SceneChanger.instance.LoadNextLevel("Level1"); // Thay "Level1" bằng tên Scene của anh
    }
    else
    {
        // Nếu lỡ không có SceneChanger thì load thẳng luôn cho đỡ lỗi
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
    }
}
}
