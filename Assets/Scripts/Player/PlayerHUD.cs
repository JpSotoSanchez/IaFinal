using LethalFactory.Collectibles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LethalFactory.Player {
    [RequireComponent(typeof(PlayerCharacter))]
    public class PlayerHUD : MonoBehaviour {
        [Header("Vida y Estado")]
        [SerializeField] private Image healthFillImage;
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private TextMeshProUGUI stateText;

        [Header("Objetivo (Rúbrica)")]
        [SerializeField] private TextMeshProUGUI objectiveText;
        [SerializeField] private int targetItems = 5;

        [Header("Notificaciones y Mira")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private GameObject crosshairObject;
        [SerializeField] private float messageDuration = 2.5f;

        private PlayerCharacter _character;
        private PlayerNoise _noise;
        private PlayerTools _tools;

        private int _collectedCount = 0;
        private float _messageUntil;

        private void Awake() {
            _character = GetComponent<PlayerCharacter>();
            _noise = GetComponent<PlayerNoise>();
            _tools = GetComponent<PlayerTools>();
            SetupHealthFill();
        }

        // Image.fillAmount solo funciona si la imagen es tipo Filled Y tiene un Sprite.
        // Sin sprite Unity dibuja el rectángulo completo y la barra nunca baja.
        private void SetupHealthFill() {
            if (healthFillImage == null) return;

            if (healthFillImage.sprite == null) {
                Texture2D tex = Texture2D.whiteTexture;
                healthFillImage.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            }

            healthFillImage.type = Image.Type.Filled;
            healthFillImage.fillMethod = Image.FillMethod.Horizontal;
            healthFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        private void Start() {
            UpdateObjectiveUI();
            if (messageText != null) messageText.text = "";
        }

        private void OnEnable() {
            _character.Damaged += OnDamaged;
            _character.Died += OnDied;
            if (_tools != null) _tools.Feedback += ShowMessage;
            Collectible.AnyCollected += OnCollected;
        }

        private void OnDisable() {
            _character.Damaged -= OnDamaged;
            _character.Died -= OnDied;
            if (_tools != null) _tools.Feedback -= ShowMessage;
            Collectible.AnyCollected -= OnCollected;
        }

        private void Update() {
            UpdateHealthAndState();
            UpdateCrosshair();

            if (messageText != null && Time.time >= _messageUntil && !string.IsNullOrEmpty(messageText.text)) {
                messageText.text = "";
            }
        }

        private void UpdateHealthAndState() {
            float ratio = _character.MaxHealth > 0 ? (float)_character.Health / _character.MaxHealth : 0f;

            if (healthFillImage != null) {
                healthFillImage.fillAmount = ratio;
                healthFillImage.color = Color.Lerp(Color.red, Color.green, ratio);
            }

            if (healthText != null)
                healthText.text = $"{_character.Health}/{_character.MaxHealth}";

            if (stateText != null)
                stateText.text = StateLabel();
        }

        private void UpdateCrosshair() {
            if (crosshairObject != null) {
                bool shouldShow = !_character.IsDead && Cursor.lockState == CursorLockMode.Locked;
                if (crosshairObject.activeSelf != shouldShow)
                    crosshairObject.SetActive(shouldShow);
            }
        }

        private void OnDamaged(int amount) => ShowMessage($"Recibiste {amount} de daño");

        private void OnCollected(Collectible item) {
            _collectedCount++;
            UpdateObjectiveUI();
            ShowMessage($"Recogiste {item.DisplayName}");
        }

        private void UpdateObjectiveUI() {
            if (objectiveText != null) {
                objectiveText.text = $"OBJETOS: {_collectedCount} / {targetItems}";
                if (_collectedCount >= targetItems)
                    objectiveText.color = Color.green;
            }
        }

        private void OnDied() => ShowMessage("MORISTE", float.PositiveInfinity);

        private void ShowMessage(string text) => ShowMessage(text, messageDuration);

        private void ShowMessage(string text, float duration) {
            if (messageText == null) return;
            messageText.text = text;
            _messageUntil = Time.time + duration;
        }

        private string StateLabel() {
            if (_character.IsDead) return "MUERTO";
            if (_noise != null && _noise.IsRunning) return "CORRIENDO";
            return _character.IsMoving ? "CAMINANDO" : "QUIETO";
        }
    }
}