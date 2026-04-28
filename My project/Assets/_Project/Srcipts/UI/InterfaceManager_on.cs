using System.Collections;
using System.Diagnostics;
using System.IO;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class InterfaceManager_on : MonoBehaviour
{
    [Header("Меню")]
    [SerializeField] private GameObject menuPanel;

    [Header("HUD")]
    [SerializeField] private GameObject gameHUD;

    [Header("Blur Image")]
    [SerializeField] private GameObject blurImage;

    [SerializeField] private int mainMenuSceneIndex = 2;

    [Header("Audio Fade")]
    [SerializeField, Range(0.05f, 1f)] private float fadeDuration = 0.25f;
    private Coroutine fadeCoroutine;

    private bool isMenuOpen = false;

    private void Start()
    {
        // Проверяем EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        CloseMenuAtStart();
        StopFade();
        fadeCoroutine = StartCoroutine(FadeVolumeTo(1f));
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isMenuOpen)
                CloseMenu();
            else
                OpenMenu();
        }
    }

    public void OpenMenu()
    {
        if (menuPanel == null) return;

        isMenuOpen = true;

        StopFade();
        fadeCoroutine = StartCoroutine(FadeVolumeTo(0f));

        menuPanel.SetActive(true);

        // Обязательно ставим Canvas и GraphicRaycaster
        Canvas canvas = menuPanel.GetComponent<Canvas>();
        if (canvas == null)
            canvas = menuPanel.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        if (menuPanel.GetComponent<GraphicRaycaster>() == null)
            menuPanel.AddComponent<GraphicRaycaster>();

        if (gameHUD != null)
            gameHUD.SetActive(true); // HUD оставляем видимым

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (blurImage != null)
        {
            blurImage.SetActive(true);
            var img = blurImage.GetComponent<Image>();
            if (img != null) img.raycastTarget = false; // Не блокируем клики
        }
    }

    public void CloseMenu()
    {
        if (menuPanel == null) return;

        isMenuOpen = false;

        StopFade();
        fadeCoroutine = StartCoroutine(FadeVolumeTo(1f));

        menuPanel.SetActive(false);

        if (gameHUD != null)
            gameHUD.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (blurImage != null)
            blurImage.SetActive(false);
    }

    public void ResumeGame()
    {
        CloseMenu();
    }

    public void QuitGame()
    {
        UnityEngine.Debug.Log("Выход из игры");

        var carSaveSystem = FindObjectOfType<CarSaveSystem>();
        if (carSaveSystem != null)
            carSaveSystem.SaveCarData();

        if (PhotonNetwork.IsConnected)
            PhotonNetwork.Disconnect();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void QuitToMenu()
    {
        var carSaveSystem = FindObjectOfType<CarSaveSystem>();
        if (carSaveSystem != null)
            carSaveSystem.SaveCarData();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (PhotonNetwork.IsConnected)
            StartCoroutine(DisconnectAndLoadMenu());
        else
            SceneManager.LoadScene(mainMenuSceneIndex);
    }

    private IEnumerator DisconnectAndLoadMenu()
    {
        PhotonNetwork.Disconnect();
        while (PhotonNetwork.IsConnected)
            yield return null;

        SceneManager.LoadScene(mainMenuSceneIndex);
    }

    private void CloseMenuAtStart()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (gameHUD != null)
            gameHUD.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isMenuOpen = false;

        if (blurImage != null)
            blurImage.SetActive(false);
    }

    private void StopFade()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }

    private IEnumerator FadeVolumeTo(float target)
    {
        float start = AudioListener.volume;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            AudioListener.volume = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }

        AudioListener.volume = target;
        fadeCoroutine = null;
    }

    public void GetPdf()
    {
        string pdfPath = Path.Combine(Application.dataPath, "Helper", "Documentation.pdf");
        UnityEngine.Debug.Log($"Попытка открыть PDF: {pdfPath}");

        if (File.Exists(pdfPath))
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = pdfPath,
                    UseShellExecute = true
                });
                UnityEngine.Debug.Log("PDF успешно открыт");
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"Ошибка открытия PDF: {e.Message}");
            }
        }
        else
        {
            UnityEngine.Debug.LogError($"PDF файл не найден: {pdfPath}");
        }
    }
}
