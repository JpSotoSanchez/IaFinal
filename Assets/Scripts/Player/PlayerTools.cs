using System;
using LethalFactory.Audio;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LethalFactory.Player
{
    public class PlayerTools : MonoBehaviour
    {
        [Header("Referencias")]
        [Tooltip("Desde dónde se apunta. Si se deja vacío se usa la Camera hija")]
        [SerializeField] private bool aimFromCamera = true;
        [SerializeField] private Transform aimOrigin;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Pala")]
        [SerializeField] private float shovelDamage = 1f;
        [SerializeField] private float shovelRange = 2.5f;
        [SerializeField] private float shovelCooldown = 0.6f;

        [Header("Aturdidor")]
        [SerializeField] private float stunRange = 12f;
        [SerializeField] private float stunDuration = 4f;
        [SerializeField] private float stunCooldown = 3f;

        [Header("Tirar objeto")]
        [SerializeField] private float dropNoiseRadius = 20f;
        [SerializeField] private float dropCooldown = 1f;

        [Header("Sonidos (categoría Efectos)")]
        [SerializeField] private AudioClip shovelHitSound;
        [SerializeField] private AudioClip shovelMissSound;
        [SerializeField] private AudioClip stunSound;
        [SerializeField, Range(0f, 1f)] private float toolsVolume = 1f;

        [Header("Ruido que atrae enemigos (0 = sin ruido)")]
        [SerializeField] private float shovelNoiseRadius = 10f;
        [SerializeField] private float stunNoiseRadius = 15f;

        public event Action<string> Feedback;

        private PlayerNoise _noise;
        private readonly RaycastHit[] _hits = new RaycastHit[16];
        private bool _cursorWasLocked;
        private float _nextShovelTime;
        private float _nextStunTime;
        private float _nextDropTime;

        public float StunCooldownRemaining => Mathf.Max(0f, _nextStunTime - Time.time);

        private void Awake()
        {
            _noise = GetComponent<PlayerNoise>();

            // Se apunta desde la cámara para que el rayo salga del centro de la pantalla (la mira)
            // y siga el movimiento vertical del mouse. Un hueso del modelo (p. ej. "Aim Pivot")
            // no sirve: no rota con la cámara y se mueve con las animaciones.
            Camera cam = GetComponentInChildren<Camera>();
            if (aimFromCamera && cam != null) aimOrigin = cam.transform;
            else if (aimOrigin == null) aimOrigin = cam != null ? cam.transform : transform;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard kb = Keyboard.current;

            // El Explorer usa el clic izq. para volver a capturar el cursor: ese clic no debe
            // contar como golpe, por eso solo se usan herramientas si ya estaba capturado.
            if (!_cursorWasLocked || Cursor.lockState != CursorLockMode.Locked) return;

            if (mouse != null && mouse.leftButton.wasPressedThisFrame) UseShovel();
            if (mouse != null && mouse.rightButton.wasPressedThisFrame) UseStunner();
            if (kb != null && kb.qKey.wasPressedThisFrame) DropObject();
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private void OnDisable()
        {
            _cursorWasLocked = false;
        }

        // ------------------------------------------------------------------
        // Herramientas
        // ------------------------------------------------------------------

        public void UseShovel()
        {
            if (Time.time < _nextShovelTime) return;
            _nextShovelTime = Time.time + shovelCooldown;

            EnemyController enemy = RaycastEnemy(shovelRange);
            bool hits = enemy != null && !enemy.IsDead;

            PlaySound(hits ? shovelHitSound : shovelMissSound);
            MakeNoise(shovelNoiseRadius);

            if (!hits)
            {
                Send("Golpe de pala al aire");
                return;
            }

            enemy.TakeHit(shovelDamage);
            Send(enemy.invulnerable ? $"La pala no le hace nada a {enemy.name}" : $"Golpe de pala a {enemy.name}");
        }

        public void UseStunner()
        {
            if (Time.time < _nextStunTime)
            {
                Send($"Aturdidor recargando ({StunCooldownRemaining:0.0}s)");
                return;
            }
            _nextStunTime = Time.time + stunCooldown;

            // Suena y hace ruido al disparar, le dé o no a algo
            PlaySound(stunSound);
            MakeNoise(stunNoiseRadius);

            EnemyController enemy = RaycastEnemy(stunRange);
            if (enemy == null || enemy.IsDead)
            {
                Send("El aturdidor no le dio a nada");
                return;
            }

            if (!enemy.canBeStunned)
            {
                Send($"{enemy.name} no se puede aturdir");
                return;
            }

            enemy.Stun(stunDuration);
            Send($"Aturdiste a {enemy.name}");
        }

        public void DropObject()
        {
            if (Time.time < _nextDropTime) return;
            _nextDropTime = Time.time + dropCooldown;

            MakeNoise(dropNoiseRadius);
            Send("Tiraste un objeto (ruido)");
        }

        private void PlaySound(AudioClip clip)
        {
            GameAudio.PlaySfx(clip, aimOrigin.position, toolsVolume);
        }

        // Ruido para la IA: los enemigos que lo "escuchan" van hacia el jugador
        private void MakeNoise(float radius)
        {
            if (radius <= 0f) return;
            if (_noise != null) _noise.EmitNoise(radius);
            else NoiseSystem.Emit(transform.position, radius);
        }

        // ------------------------------------------------------------------
        // Utilidades
        // ------------------------------------------------------------------

        // Primer objeto que toca el rayo (ignorando al propio jugador). Si es un enemigo lo regresa;
        // si es una pared u otra cosa regresa null.
        private EnemyController RaycastEnemy(float range)
        {
            // Visible en la vista Scene durante 1 s: sirve para comprobar hacia dónde sale el rayo.
            Debug.DrawRay(aimOrigin.position, aimOrigin.forward * range, Color.magenta, 1f);

            int count = Physics.RaycastNonAlloc(aimOrigin.position, aimOrigin.forward, _hits, range,
                                                hitMask, QueryTriggerInteraction.Ignore);

            RaycastHit? closest = null;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = _hits[i];
                if (hit.transform.IsChildOf(transform)) continue;
                if (closest == null || hit.distance < closest.Value.distance) closest = hit;
            }

            return closest?.collider.GetComponentInParent<EnemyController>();
        }

        private void Send(string message)
        {
            Debug.Log("[PlayerTools] " + message, this);
            Feedback?.Invoke(message);
        }
    }
}
