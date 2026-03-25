using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class SceneChanger : MonoBehaviour
{
    [Header("Cấu hình Hiệu ứng")]
    public Animator transition;
    public GameObject mainMenuUI;
    public float transitionTime = 1f;

    public static SceneChanger instance;
    public TextMeshProUGUI loadingText; // Kéo Object LoadingText vào đây
    public float blinkSpeed = 2f;
    private Coroutine blinkCoroutine;

    #region Hệ thống Singleton & Khởi tạo
    void Awake()
{
    if (instance == null)
    {
        instance = this;
        DontDestroyOnLoad(gameObject);

        // TỰ ĐỘNG TÌM TEXT: Nếu ô loadingText đang trống, code sẽ tự tìm con của nó
        if (loadingText == null)
        {
            // Tìm trong các object con cái nào có component TextMeshProUGUI
            loadingText = GetComponentInChildren<TextMeshProUGUI>(true); 
        }
    }
    else
    {
        Destroy(gameObject);
        return;
    }
    ResetFadeEffect();
}
    #endregion

    #region Xử lý Sự kiện Load Scene (Tự động sáng màn hình)
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        if (loadingText != null) loadingText.gameObject.SetActive(false);
        
        ResetFadeEffect();
    }

    private void ResetFadeEffect()
    {
        if (transition != null)
        {
            transition.Play("FadeIn", 0, 0f);
        }
    }
    #endregion

    #region Logic Chuyển Cảnh
    public void LoadNextLevel(string sceneName) 
    {
        if (mainMenuUI != null) mainMenuUI.SetActive(false);
        StartCoroutine(LoadLevelRoutine(sceneName));
    }

    private IEnumerator LoadLevelRoutine(string sceneName)
    {
        // 1. Hiện chữ Loading và bắt đầu nhấp nháy
        if (loadingText != null) 
        {
            loadingText.gameObject.SetActive(true);
            blinkCoroutine = StartCoroutine(BlinkText());
        }

        transition.SetTrigger("StartFade");

        // 2. Đợi theo Transition Time (anh chỉnh 1.5 - 2s cho chậm)
        yield return new WaitForSeconds(transitionTime);

        // 3. Load Scene
        SceneManager.LoadScene(sceneName);
    }
    IEnumerator BlinkText()
    {
        while (true)
        {
            // Công thức toán học giúp Alpha chạy mượt từ 0 đến 1
            float alpha = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f;
            loadingText.color = new Color(loadingText.color.r, loadingText.color.g, loadingText.color.b, alpha);
            yield return null;
        }
    }
    #endregion
}