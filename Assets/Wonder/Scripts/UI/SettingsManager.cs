using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [Header("UI Panels")]
public GameObject settingsPanel; // Kéo cái SettingPanel vào đây

public void OpenSettings()
{
    settingsPanel.SetActive(true); // Hiện menu lên
}

public void CloseSettings()
{
    settingsPanel.SetActive(false); // Ẩn menu đi
}

    private void Start()
    {
        LoadSettings();
    }

    public void SetVolume(float volume)
{
    Debug.Log("Đang chỉnh âm lượng sang: " + volume); // Thêm dòng này
    float dB = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20;
    myMixer.SetFloat("MasterVol", dB);
    PlayerPrefs.SetFloat("SavedVolume", volume);
}

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        
        PlayerPrefs.SetInt("SavedFullscreen", isFullscreen ? 1 : 0);
    }

    private void LoadSettings()
    {
        // Load Volume
        float savedVol = PlayerPrefs.GetFloat("SavedVolume", 0.75f); // Mặc định 75%
        volumeSlider.value = savedVol;
        SetVolume(savedVol);

        bool savedFull = PlayerPrefs.GetInt("SavedFullscreen", 1) == 1; // Mặc định bật
        fullscreenToggle.isOn = savedFull;
        SetFullscreen(savedFull);
    }
}