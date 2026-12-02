using LethalFactory.Audio;
using LethalFactory.Collectibles;
using LethalFactory.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LethalFactory
{
    public class GameManager : MonoBehaviour
    {
        [Header("Canvas (empiezan desactivados)")]
        [SerializeField] private GameObject winCanvas;
        [SerializeField] private GameObject loseCanvas;

        [Header("Jugador")]
        [Tooltip("Si se deja vacío se busca el PlayerCharacter de la escena")]
        [SerializeField] private PlayerCharacter player;

        [Header("Escenas")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Sonidos (categoría Efectos)")]
        [SerializeField] private AudioClip loseSound;
        [SerializeField, Range(0f, 1f)] private float loseVolume = 1f;

        private int _totalCollectibles;
        private int _collected;
        private bool _gameOver;

        public int TotalCollectibles => _totalCollectibles;
        public int Collected => _collected;
        public bool IsGameOver => _gameOver;

        private void Awake()
        {
            Time.timeScale = 1f;

            // Respaldo: si no se asignaron en el Inspector, buscarlos por nombre en la escena.
            if (winCanvas == null) winCanvas = FindSceneObject("WinCanva");
            if (loseCanvas == null) loseCanvas = FindSceneObject("LoseCanva");

            if (winCanvas != null) winCanvas.SetActive(false);
            if (loseCanvas != null) loseCanvas.SetActive(false);

            if (player == null)
                player = FindFirstObjectByType<PlayerCharacter>();
        }

        /// <summary>Busca un GameObject raíz por nombre, aunque esté desactivado.</summary>
        private GameObject FindSceneObject(string objectName)
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                if (root.name == objectName) return root;

            Debug.LogWarning($"[GameManager] No se encontró '{objectName}' en la escena; asígnalo en el Inspector.", this);
            return null;
        }

        private void OnEnable()
        {
            Collectible.AnyCollected += OnCollected;
            if (player != null) player.Died += Lose;
        }

        private void OnDisable()
        {
            Collectible.AnyCollected -= OnCollected;
            if (player != null) player.Died -= Lose;
        }

        private void Start()
        {
            _totalCollectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;

            if (_totalCollectibles == 0)
                Debug.LogWarning("[GameManager] No hay coleccionables en la escena: no se puede ganar.", this);
            if (player == null)
                Debug.LogWarning("[GameManager] No se encontró un PlayerCharacter: no se puede perder.", this);
        }

        private void OnCollected(Collectible item)
        {
            if (_gameOver) return;

            _collected++;
            Debug.Log($"[GameManager] Coleccionables: {_collected}/{_totalCollectibles}", this);

            if (_collected >= _totalCollectibles) Win();
        }

        private void Win() => EndGame(winCanvas, "Ganaste");

        private void Lose()
        {
            if (_gameOver) return;
            EndGame(loseCanvas, "Perdiste");
            Play2D(loseSound, loseVolume);
        }

        // Sonido 2D (igual en ambos oídos, sin importar dónde esté la cámara).
        // ignoreListenerPause: se sigue oyendo aunque algo pause el audio del juego.
        private void Play2D(AudioClip clip, float volume)
        {
            if (clip == null) return;

            AudioSource source = GetComponent<AudioSource>();
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = true;

            source.PlayOneShot(clip, volume * GameAudio.GetVolume(AudioCategory.Sfx));
        }

        private void EndGame(GameObject canvas, string result)
        {
            if (_gameOver) return;
            _gameOver = true;

            if (canvas != null) canvas.SetActive(true);

            // Pausa: se detienen la física, los NavMeshAgent y todo lo que usa Time.deltaTime.
            Time.timeScale = 0f;

            // El mouse look no depende del tiempo, así que también se apagan los controles.
            if (player != null) player.SetControlsEnabled(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log($"[GameManager] {result}", this);
        }

        // ------------------------------------------------------------------
        // Para los botones de los Canvas (OnClick)
        // ------------------------------------------------------------------

        /// <summary>Botón "Reintentar": recarga la escena actual.</summary>
        public void Restart()
        {
            ResetTime();
            LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>Botón "Menú principal".</summary>
        public void GoToMainMenu()
        {
            ResetTime();
            LoadScene(mainMenuSceneName);
        }

        private static void ResetTime()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        private static void LoadScene(string sceneName)
        {
            if (SceneTransition.Instance != null)
                SceneTransition.Instance.LoadSceneSmooth(sceneName);
            else
                SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
            ResetTime();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
