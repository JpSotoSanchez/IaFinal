using System;
using LethalFactory.Audio;
using LethalFactory.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LethalFactory.Collectibles
{
    public class Collectible : MonoBehaviour
    {
        public static event Action<Collectible> AnyCollected;

        [SerializeField] private string displayName = "Chatarra";
        [SerializeField] private AudioClip pickupSound;
        [SerializeField, Range(0f, 1f)] private float pickupVolume = 0.8f;

        [Tooltip("Distancia (en metros) desde la que se puede recoger. Se ve como esfera verde al seleccionarlo")]
        [SerializeField, Min(0.1f)] private float pickupRadius = 1.5f;

        [Header("Sonido de glitch en bucle (solo lo oye el jugador, no atrae enemigos)")]
        [SerializeField] private AudioClip idleSound;
        [SerializeField, Range(0f, 1f)] private float idleVolume = 0.5f;
        [Tooltip("A esta distancia o menos se oye a todo volumen")]
        [SerializeField] private float idleMinDistance = 1f;
        [Tooltip("Más lejos de esta distancia ya no se oye")]
        [SerializeField] private float idleMaxDistance = 10f;

        private PlayerCharacter _playerInRange;
        private SphereCollider _pickupTrigger;

        public string DisplayName => displayName;

        private void Awake()
        {
            // El área de recogida es una esfera con pickupRadius. Se apagan los otros triggers
            // del objeto para que no se encimen y den entradas/salidas falsas.
            foreach (Collider col in GetComponents<Collider>())
            {
                if (col.isTrigger) col.enabled = false;
            }

            _pickupTrigger = gameObject.AddComponent<SphereCollider>();
            _pickupTrigger.isTrigger = true;
            ApplyRadius();

            SetupIdleSound();
        }

        // Sonido 3D en bucle: se oye más fuerte al acercarse, ayuda a encontrar el objeto.
        // Es solo audio: no llama a NoiseSystem, así que los enemigos no reaccionan.
        private void SetupIdleSound()
        {
            if (idleSound == null) return;

            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = idleSound;
            source.loop = true;
            source.playOnAwake = false;
            source.volume = idleVolume;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = idleMinDistance;
            source.maxDistance = idleMaxDistance;

            // Se agrega después de fijar el volumen: AudioChannel lo toma como volumen base
            AudioChannel channel = gameObject.AddComponent<AudioChannel>();
            channel.Category = AudioCategory.Sfx;

            // Empieza en un punto al azar para que varios coleccionables no suenen sincronizados
            source.time = UnityEngine.Random.Range(0f, idleSound.length);
            source.Play();
        }

        private void OnValidate()
        {
            // Permite cambiar el radio en el Inspector durante el Play
            if (_pickupTrigger != null) ApplyRadius();
        }

        private void ApplyRadius()
        {
            // El radio del SphereCollider es local: se compensa la escala para que sean metros reales
            Vector3 s = transform.lossyScale;
            float scale = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
            _pickupTrigger.radius = scale > 0f ? pickupRadius / scale : pickupRadius;
        }

        private void Update()
        {
            if (_playerInRange == null || _playerInRange.IsDead) return;

            // En pausa o al terminar la partida el tiempo está en 0: no se recoge nada
            if (Time.timeScale == 0f) return;

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.eKey.wasPressedThisFrame)
                Collect();
        }

        private void OnTriggerEnter(Collider other)
        {
            // Solo el jugador puede recogerlo
            PlayerCharacter player = other.GetComponentInParent<PlayerCharacter>();
            if (player != null) _playerInRange = player;
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerCharacter>() == _playerInRange)
                _playerInRange = null;
        }

        private void Collect()
        {
            GameAudio.PlaySfx(pickupSound, transform.position, pickupVolume);

            AnyCollected?.Invoke(this);
            Destroy(gameObject);
        }

        private void OnGUI()
        {
            if (_playerInRange == null || _playerInRange.IsDead || Time.timeScale == 0f) return;

            const float width = 260f;
            Rect rect = new Rect((Screen.width - width) / 2f, Screen.height / 2f + 30f, width, 24f);
            GUI.Box(rect, $"[E] Recoger {displayName}");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, pickupRadius);
        }
    }
}
