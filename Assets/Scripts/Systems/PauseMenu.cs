using LethalFactory.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LethalFactory
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject pauseCanvas;

        [Tooltip("Si se dejan vacíos se buscan en la escena")]
        [SerializeField] private PlayerCharacter player;
        [SerializeField] private GameManager gameManager;

        public static bool IsPaused { get; private set; }

        private void Awake()
        {
            if (pauseCanvas != null) pauseCanvas.SetActive(false);
            if (player == null) player = FindFirstObjectByType<PlayerCharacter>();
            if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
            IsPaused = false;
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

            if (IsPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (IsPaused) return;
            if (gameManager != null && gameManager.IsGameOver) return;
            if (player != null && player.IsDead) return;

            IsPaused = true;
            if (pauseCanvas != null) pauseCanvas.SetActive(true);

            Time.timeScale = 0f;
            AudioListener.pause = true;
            if (player != null) player.SetControlsEnabled(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Resume()
        {
            if (!IsPaused) return;

            IsPaused = false;
            if (pauseCanvas != null) pauseCanvas.SetActive(false);

            Time.timeScale = 1f;
            AudioListener.pause = false;
            if (player != null) player.SetControlsEnabled(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDestroy()
        {
            // Si se cambia de escena estando en pausa, no dejar el juego congelado.
            if (IsPaused)
            {
                IsPaused = false;
                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
        }
    }
}
