using UnityEngine;
using UnityEngine.AI;

// Enemigo 3: es ciego, solo reacciona a los ruidos.
// Nunca usa la posición del jugador para encontrarlo, solo para saber si el golpe le dio.
public class Enemigo3Controller : EnemyController
{
    [Header("Ruido")]
    public float noisePerMeter = 0.1f;  // caminar (5 m) suma 0.5, correr (15 m) 1.5, tirar objeto (20 m) 2
    public float noiseLimit = 5f;       // con este nivel empieza a perseguir
    public float noiseCooldown = 0.5f;  // cuánto baja el nivel por segundo
    public float priorityCooldown = 5f; // qué tan rápido olvida la prioridad de un ruido

    [Header("Suspicious")]
    public float suspiciousSpeed = 3.5f;
    public float listenTime = 4f;       // cuánto se queda escuchando al llegar

    [Header("Chasing")]
    public float chaseSpeed = 6f;
    public float lungeSpeed = 10f;      // acelera cuando está cerca del ruido
    public float lungeDistance = 5f;

    [Header("Rugido")]
    public float roarRadius = 20f;
    public float roarTime = 1f;
    public float roarCooldown = 15f;

    [Header("Attack")]
    public int damage = 50;
    public float attackDelay = 0.3f;
    public float attackCooldown = 1.5f;

    [Header("Debug Enemigo 3")]
    public float noiseLevel = 0;
    public float noisePriority = 0;

    float nextRoarTime = 0;

    public override State GetInitialState()
    {
        return new Enemigo3Patrol(this.gameObject, agent, animator, player);
    }

    protected override void Update()
    {
        noiseLevel = Mathf.Max(0, noiseLevel - noiseCooldown * Time.deltaTime);
        noisePriority = Mathf.Max(0, noisePriority - priorityCooldown * Time.deltaTime);
        base.Update();
        if (animator != null) animator.SetFloat("Speed", IsDead ? 0 : agent.velocity.magnitude);
    }

    // Todos los ruidos suben el nivel, pero solo va al que tenga más prioridad
    // (el que se escucha más fuerte desde donde está).
    protected override void HearNoise(Vector3 position, float radius)
    {
        float distancia = Vector3.Distance(transform.position, position);
        if (!canHear || IsDead || distancia > radius) return;

        // El máximo pasa un poco del límite para que no baje de él al siguiente frame
        noiseLevel = Mathf.Min(noiseLevel + radius * noisePerMeter, noiseLimit * 1.5f);

        float prioridad = radius - distancia;
        if (prioridad >= noisePriority)
        {
            noisePriority = prioridad;
            noisePosition = position;
            heardNoise = true;
        }
    }

    // Avisa a los enemigos cercanos dónde fue el ruido. Regresa false si acaba de rugir.
    public bool Roar()
    {
        if (Time.time < nextRoarTime) return false;
        nextRoarTime = Time.time + roarCooldown;

        foreach (Collider col in Physics.OverlapSphere(transform.position, roarRadius))
        {
            EnemyController otro = col.GetComponentInParent<EnemyController>();
            if (otro != null && otro != this) otro.Alert(noisePosition);
        }
        return true;
    }

    // Deja lista la cápsula al agregar el script en el editor
    void Reset()
    {
        canHear = true;
        eyeHeight = 0.6f;
        patrolSpeed = 1.5f;
        visionDistance = 0f;            // es ciego
        attackDistance = 2.5f;

        NavMeshAgent capsula = GetComponent<NavMeshAgent>();
        if (capsula == null) return;
        capsula.baseOffset = 1f;        // el pivote de la cápsula está en el centro
        capsula.height = 2f;
        capsula.radius = 0.5f;
        capsula.angularSpeed = 480f;
        capsula.acceleration = 25f;
    }
}
