using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SimpleMenu : MonoBehaviour
{
    [Header("Menu Elements")]
    public RectTransform[] menuOptions; // Gán Play, Settings, Quit
    public RectTransform diamondLeft;
    public RectTransform diamondRight;

    [Header("Settings UI")]
    public GameObject settingsPanel; // Kéo SettingPanel vào đây
    public GameObject menuUI;
    public float offset = 100f;
    public float rotationSpeed = 150f;

    private int selectedIndex = 0;
    private bool isSettingsOpen = false;

    void Update()
    {
        if (isSettingsOpen)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseSettingsMenu();
            }
            return; 
        }

        HandleNavigation();

        UpdateDiamonds();
        UpdateTextEffects();

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            ExecuteSelection();
        }
    }

    void HandleNavigation()
    {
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
    }

    void ExecuteSelection()
    {
        switch (selectedIndex)
        {
            case 0: // Play
                if (SceneChanger.instance != null) SceneChanger.instance.LoadNextLevel("Level1");
                else SceneManager.LoadScene("Level1");
                break;
            case 1: 
            OpenSettingsMenu(); 
            break;
            case 2: // Quit
                Debug.Log("Quit Game!");
                Application.Quit();
                break;
        }
    }

    public void OpenSettingsMenu()
{
    settingsPanel.SetActive(true);
    GameObject.Find("MenuUI").SetActive(false); // Ẩn menu chính đi cho đỡ rối
    isSettingsOpen = true;
}



public void CloseSettingsMenu()
{
    isSettingsOpen = false;
    settingsPanel.SetActive(false);
    
    if (menuUI != null) 
    {
        menuUI.SetActive(true); // Hiện lại menu chính
    }
    else 
    {
        Debug.LogError("Anh chưa kéo MenuUI vào ô trống trong Inspector kìa!");
    }

    // Reset chuột để bấm được nút
    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;
}

    void UpdateDiamonds()
    {
        Vector3 targetPos = menuOptions[selectedIndex].position;
        Vector3 targetLeft = new Vector3(targetPos.x - offset, targetPos.y, targetPos.z);
        Vector3 targetRight = new Vector3(targetPos.x + offset, targetPos.y, targetPos.z);

        diamondLeft.position = Vector3.Lerp(diamondLeft.position, targetLeft, 10f * Time.deltaTime);
        diamondRight.position = Vector3.Lerp(diamondRight.position, targetRight, 10f * Time.deltaTime);

        diamondLeft.Rotate(0, rotationSpeed * Time.deltaTime, 0);
        diamondRight.Rotate(0, -rotationSpeed * Time.deltaTime, 0);
    }

    void UpdateTextEffects()
    {
        for (int i = 0; i < menuOptions.Length; i++)
        {
            TextMeshProUGUI txt = menuOptions[i].GetComponent<TextMeshProUGUI>();
            if (txt == null) continue;
            if (i == selectedIndex)
            {
                float lerp = Mathf.PingPong(Time.time * 5, 1);
                txt.color = Color.Lerp(Color.white, Color.yellow, lerp);
            }
            else txt.color = new Color(0.7f, 0.7f, 0.7f);
        }
    }
    public void SetFullscreen(bool isFullscreen)
{
    Screen.fullScreen = isFullscreen;
    Debug.Log("Trạng thái toàn màn hình: " + isFullscreen);
}
}