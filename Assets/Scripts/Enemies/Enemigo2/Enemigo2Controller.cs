using UnityEngine;
using UnityEngine.AI;

// Enemigo 2: solo se mueve cuando no lo miras. Si lo miras se queda congelado.
public class Enemigo2Controller : EnemyController
{
    [Header("Chasing")]
    public float chaseSpeed = 8f;
    public float loseDistance = 25f;
    public float memoryTime = 6f;       // cuánto te sigue después de perderte de vista
    public float chaseTime = 15f;       // cuánto persigue antes de cansarse

    [Header("Resting")]
    public float restTime = 4f;

    [Header("Attack")]
    public int damage = 50;
    public float attackDelay = 0.3f;

    [Header("Debug Enemigo 2")]
    public float chaseTimer = 0;        // está aquí para que no se reinicie al congelarse

    public override State GetInitialState()
    {
        return new Enemigo2Patrol(this.gameObject, agent, animator, player);
    }

    protected override void Update()
    {
        base.Update();
        if (animator != null) animator.SetFloat("Speed", IsDead ? 0 : agent.velocity.magnitude);
    }

    // Unity llama a Reset al agregar el script en el editor: deja lista la cápsula
    void Reset()
    {
        eyeHeight = 0.6f;
        patrolSpeed = 1.5f;
        visionDistance = 15f;
        visionAngle = 60f;
        playerLookDistance = 40f;
        playerLookAngle = 55f;

        NavMeshAgent capsula = GetComponent<NavMeshAgent>();
        if (capsula == null) return;
        capsula.baseOffset = 1f;        // el pivote de la cápsula está en el centro
        capsula.height = 2f;
        capsula.radius = 0.5f;
        capsula.angularSpeed = 720f;
        capsula.acceleration = 40f;     // arranca rápido cuando dejas de mirarlo
    }
}
