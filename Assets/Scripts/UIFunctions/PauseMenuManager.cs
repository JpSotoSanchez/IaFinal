using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour {
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI messageText;

    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool _isPaused = false;
    private const string VOLUME_KEY = "GlobalVolume";

    private void Start() {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null) {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetGlobalVolume);
        }
    }

    private void Update() {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) {
            if (_isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame() {
        _isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        messageText.enabled = false;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame() {
        _isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetGlobalVolume(float value) {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VOLUME_KEY, value);
        PlayerPrefs.Save();
    }

    public void ReturnToMainMenu() {
        _isPaused = false;
        Time.timeScale = 1f;

        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadSceneSmooth(mainMenuSceneName);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }
}