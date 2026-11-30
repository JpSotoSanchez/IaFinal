using UnityEngine;
using UnityEngine.AI;

// Es el StateController de clase, pero como base: cada enemigo hereda de aquí
// y solo dice con qué estado empieza.
[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;            // si está vacío busca el tag Player
    public Transform[] checkpoints;     // si está vacío patrulla a puntos aleatorios

    [Header("Patrulla")]
    public float patrolSpeed = 2f;
    public float patrolRadius = 15f;

    [Header("Vista")]
    public float visionDistance = 10f;
    public float visionAngle = 45f;
    public float eyeHeight = 1.6f;      // desde el pivote (en una cápsula es 0.6)
    public LayerMask visionMask = ~0;

    [Header("Mirada del jugador")]
    public float playerLookDistance = 25f;
    public float playerLookAngle = 50f;     // casi todo lo que se ve en pantalla

    [Header("Oído")]
    public bool canHear = false;
    public bool canBeAlerted = true;    // si otro enemigo ruge, va a investigar

    [Header("Combate")]
    public float attackDistance = 1.8f;
    public float health = 5f;
    public bool invulnerable = false;
    public bool canBeStunned = true;

    [Header("Debug")]
    public State.STATE stateName;       // para ver el estado en el Inspector
    public bool playerIsLooking;        // último resultado de isPlayerLookingAtMe()
    public bool logStates = true;       // escribe en la consola cada cambio de estado

    // Memoria que se conserva al cambiar de estado
    [HideInInspector] public int currentCheckpointIndex = 0;
    [HideInInspector] public Vector3 lastKnownPosition;
    [HideInInspector] public bool alerted = false;      // Patrol va a lastKnownPosition
    [HideInInspector] public Vector3 noisePosition;
    [HideInInspector] public bool heardNoise = false;   // el estado lo regresa a false al atenderlo

    public bool IsDead { get; private set; }
    public Vector3 EyePosition => transform.position + Vector3.up * eyeHeight;
    public Vector3 BodyPosition => agent.transform.position + Vector3.up * (agent.height * 0.5f - agent.baseOffset);

    protected NavMeshAgent agent;
    protected Animator animator;
    protected State currentState;

    // Estado con el que empieza, y al que regresa después de estar aturdido
    public abstract State GetInitialState();

    void OnEnable() { NoiseSystem.OnNoise += HearNoise; }
    void OnDisable() { NoiseSystem.OnNoise -= HearNoise; }

    protected virtual void Start()
    {
        agent = this.GetComponent<NavMeshAgent>();
        animator = this.GetComponentInChildren<Animator>();   // el modelo es hijo del enemigo

        if (player == null)
        {
            GameObject objeto = GameObject.FindGameObjectWithTag("Player");
            if (objeto != null) player = objeto.transform;
        }
        if (player == null || player.GetComponent<IPlayer>() == null)
        {
            Debug.LogError(name + ": falta el jugador (tag Player y PlayerCharacter)", this);
            enabled = false;
            return;
        }
        if (!agent.isOnNavMesh)
        {
            Debug.LogError(name + ": no está sobre el NavMesh, falta hacer el Bake", this);
            enabled = false;
            return;
        }
        currentState = GetInitialState();
    }

    protected virtual void Update()
    {
        if (IsDead) return;
        currentState = currentState.Process();
        if (logStates && currentState.name != stateName)
        {
            float distancia = Vector3.Distance(transform.position, player.position);
            Debug.Log($"{name}: {stateName} -> {currentState.name} | distancia {distancia:0.0} | me mira: {playerIsLooking}", this);
        }
        stateName = currentState.name;
    }

    // ---------- Los llama PlayerTools ----------

    public void TakeHit(float damage)
    {
        if (IsDead || invulnerable || currentState == null) return;
        health -= damage;
        if (health <= 0) Die();
    }

    public void Stun(float duration)
    {
        if (IsDead || !canBeStunned || currentState == null) return;
        currentState.Exit();
        currentState = new Stunned(this.gameObject, agent, animator, player, duration);
    }

    void Die()
    {
        IsDead = true;
        currentState.Exit();
        agent.enabled = false;
        // animator.SetTrigger("isDead");
        transform.Rotate(90f, 0f, 0f);   // provisional: se cae
    }

    // Lo llama otro enemigo cuando ruge
    public void Alert(Vector3 position)
    {
        if (IsDead || !canBeAlerted) return;
        lastKnownPosition = position;
        alerted = true;
    }

    protected virtual void HearNoise(Vector3 position, float radius)
    {
        if (!canHear || IsDead) return;
        if (Vector3.Distance(transform.position, position) <= radius)
        {
            noisePosition = position;
            heardNoise = true;
        }
    }

    // Dibuja la visión (amarillo) y el ataque (rojo) al seleccionar al enemigo
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 izquierda = Quaternion.Euler(0, -visionAngle, 0) * transform.forward;
        Vector3 derecha = Quaternion.Euler(0, visionAngle, 0) * transform.forward;
        Gizmos.DrawRay(EyePosition, izquierda * visionDistance);
        Gizmos.DrawRay(EyePosition, derecha * visionDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}
