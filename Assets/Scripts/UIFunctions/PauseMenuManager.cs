using LethalFactory;
using LethalFactory.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Menú de pausa: ESC abre/cierra, slider de volumen global (guardado en PlayerPrefs),
/// botones de Reanudar, Menú principal y Salir del juego.
/// Debe existir UNA sola instancia en la escena.
/// </summary>
public class PauseMenuManager : MonoBehaviour {
    [Header("UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Slider volumeSlider;
    [Tooltip("Texto opcional que muestra el volumen en porcentaje")]
    [SerializeField] private TextMeshProUGUI volumeValueText;
    [Tooltip("Mensaje del HUD que se oculta mientras el juego está en pausa (opcional)")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Escenas")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Referencias (si se dejan vacías se buscan en la escena)")]
    [SerializeField] private PlayerCharacter player;
    [SerializeField] private GameManager gameManager;

    public static bool IsPaused { get; private set; }

    private const string VOLUME_KEY = "GlobalVolume";
    private bool _messageWasEnabled;

    private void Awake() {
        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (player == null) player = FindFirstObjectByType<PlayerCharacter>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start() {
        float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null) {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.AddListener(SetGlobalVolume);
        }
        UpdateVolumeLabel(savedVolume);
    }

    private void OnDestroy() {
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(SetGlobalVolume);

        // Si se cambia de escena estando en pausa, no dejar el juego congelado.
        if (IsPaused) {
            IsPaused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }

    private void Update() {
        Keyboard kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        if (IsPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame() {
        if (IsPaused) return;
        if (gameManager != null && gameManager.IsGameOver) return;
        if (player != null && player.IsDead) return;

        IsPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);

        if (messageText != null) {
            _messageWasEnabled = messageText.enabled;
            messageText.enabled = false;
        }

        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (player != null) player.SetControlsEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame() {
        if (!IsPaused) return;

        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (messageText != null) messageText.enabled = _messageWasEnabled;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (player != null) player.SetControlsEnabled(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetGlobalVolume(float value) {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VOLUME_KEY, value);
        PlayerPrefs.Save();
        UpdateVolumeLabel(value);
    }

    private void UpdateVolumeLabel(float value) {
        if (volumeValueText != null) volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void ReturnToMainMenu() {
        UnpauseForSceneChange();

        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadSceneSmooth(mainMenuSceneName);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame() {
        UnpauseForSceneChange();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void UnpauseForSceneChange() {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
