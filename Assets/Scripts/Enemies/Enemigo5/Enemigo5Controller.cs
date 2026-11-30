using UnityEngine;
using UnityEngine.AI;

// Enemigo 5: solo usa la vista (no escucha). Entre más corre en línea recta más rápido va,
// pero a alta velocidad le cuesta girar: las esquinas son su debilidad.
public class Enemigo5Controller : EnemyController
{
    [Header("Chasing")]
    public float roarTime = 1f;         // se queda quieto mientras ruge
    public float startSpeed = 4f;
    public float maxSpeed = 14f;
    public float speedUp = 2.5f;        // cuánto acelera por segundo en línea recta
    public float loseTime = 1f;         // cuánto sigue corriendo después de perderte de vista

    [Header("Giros")]
    public float slowTurnSpeed = 240f;  // grados por segundo cuando va lento
    public float fastTurnSpeed = 50f;   // grados por segundo a velocidad máxima
    public float brakeAngle = 25f;      // si tiene que girar más que esto, frena
    public float braking = 10f;         // cuánto frena por segundo
    public float normalAcceleration = 12f;

    [Header("Investigating")]
    public float investigateSpeed = 5f;
    public float searchTime = 5f;
    public float searchTurnSpeed = 120f;

    [Header("Attack")]
    public int damage = 50;
    public float attackDelay = 0.3f;
    public float attackCooldown = 1.5f;

    [Header("Debug Enemigo 5")]
    public float currentSpeed = 0;

    public override State GetInitialState()
    {
        return new Enemigo5Patrol(this.gameObject, agent, animator, player);
    }

    protected override void Update()
    {
        base.Update();
        if (animator != null) animator.SetFloat("Speed", IsDead ? 0 : agent.velocity.magnitude);
    }

    // Deja lista la cápsula al agregar el script en el editor
    void Reset()
    {
        canHear = false;
        canBeAlerted = false;           // no escucha los rugidos de los demás
        eyeHeight = 0.6f;
        patrolSpeed = 2.5f;
        visionDistance = 20f;
        visionAngle = 60f;
        attackDistance = 2f;

        NavMeshAgent capsula = GetComponent<NavMeshAgent>();
        if (capsula == null) return;
        capsula.baseOffset = 1f;        // el pivote de la cápsula está en el centro
        capsula.height = 2f;
        capsula.radius = 0.5f;
        capsula.angularSpeed = 240f;
        capsula.acceleration = normalAcceleration;
    }
}
