using LethalFactory;
using LethalFactory.Audio;
using LethalFactory.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Menú de pausa: ESC abre/cierra, sliders de volumen de Música y Efectos (guardados en PlayerPrefs),
/// botones de Reanudar, Menú principal y Salir del juego.
/// Debe existir UNA sola instancia en la escena.
/// </summary>
public class PauseMenuManager : MonoBehaviour {
    [Header("UI")]
    [SerializeField] private GameObject pausePanel;

    [Header("Volumen")]
    [FormerlySerializedAs("volumeSlider")]
    [SerializeField] private Slider musicSlider;
    [Tooltip("Texto opcional que muestra el volumen de la música en porcentaje")]
    [FormerlySerializedAs("volumeValueText")]
    [SerializeField] private TextMeshProUGUI musicValueText;
    [SerializeField] private Slider sfxSlider;
    [Tooltip("Texto opcional que muestra el volumen de los efectos en porcentaje")]
    [SerializeField] private TextMeshProUGUI sfxValueText;

    [Header("Otros")]
    [Tooltip("Mensaje del HUD que se oculta mientras el juego está en pausa (opcional)")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Escenas")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Referencias (si se dejan vacías se buscan en la escena)")]
    [SerializeField] private PlayerCharacter player;
    [SerializeField] private GameManager gameManager;

    public static bool IsPaused { get; private set; }

    private bool _messageWasEnabled;

    private void Awake() {
        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (player == null) player = FindFirstObjectByType<PlayerCharacter>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start() {
        // Antes había un solo volumen global en AudioListener.volume; ahora va por categoría.
        AudioListener.volume = 1f;

        SetupSlider(musicSlider, AudioCategory.Music, musicValueText, SetMusicVolume);
        SetupSlider(sfxSlider, AudioCategory.Sfx, sfxValueText, SetSfxVolume);
    }

    private static void SetupSlider(Slider slider, AudioCategory category, TextMeshProUGUI label,
                                    UnityEngine.Events.UnityAction<float> onChanged) {
        float value = GameAudio.GetVolume(category);
        UpdateVolumeLabel(label, value);
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged.AddListener(onChanged);
    }

    private void OnDestroy() {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);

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

    public void SetMusicVolume(float value) {
        GameAudio.SetVolume(AudioCategory.Music, value);
        UpdateVolumeLabel(musicValueText, value);
    }

    public void SetSfxVolume(float value) {
        GameAudio.SetVolume(AudioCategory.Sfx, value);
        UpdateVolumeLabel(sfxValueText, value);
    }

    private static void UpdateVolumeLabel(TextMeshProUGUI label, float value) {
        if (label != null) label.text = Mathf.RoundToInt(value * 100f) + "%";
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
