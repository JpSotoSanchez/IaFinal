using UnityEngine;
using UnityEngine.AI;

// Enemigo 4: guardia con escopeta. Se detiene a escanear y solo te descubre si te mueves.
// Cuando ya te descubrió, quedarte quieto no sirve.
public class Enemigo4Controller : EnemyController
{
    [Header("Scanning")]
    public float scanInterval = 6f;     // cada cuánto se detiene a escanear
    public float scanTime = 4f;         // cuánto tarda en dar la vuelta completa
    public float moveThreshold = 0.2f;  // velocidad (m/s) desde la que cuenta como movimiento

    [Header("Chasing")]
    public float chaseSpeed = 4f;
    public float aggressiveTime = 8f;   // cuánto te busca después de perderte de vista
    public float searchTurnSpeed = 90f; // grados por segundo al buscarte

    [Header("Shooting")]
    public float shootDistance = 10f;
    public float aimTime = 0.8f;
    public float aimTurnSpeed = 5f;
    public float shootCooldown = 1f;
    public int pellets = 8;
    public int pelletDamage = 10;
    public float spreadAngle = 6f;
    public float shootRange = 15f;

    [Header("Reloading")]
    public int maxAmmo = 2;
    public float reloadTime = 3f;

    [Header("Golpe")]
    public int meleeDamage = 40;
    public float attackDelay = 0.5f;
    public float attackCooldown = 1f;

    [Header("Debug Enemigo 4")]
    public bool playerMoved = false;
    public int ammo;                    // está aquí para que no se reinicie entre estados

    Vector3 lastPlayerPosition;

    public override State GetInitialState()
    {
        return new Enemigo4Patrol(this.gameObject, agent, animator, player);
    }

    protected override void Start()
    {
        base.Start();
        ammo = maxAmmo;
        if (player != null) lastPlayerPosition = player.position;
    }

    protected override void Update()
    {
        // Detección de movimiento: compara la posición con la del frame anterior
        Vector3 movimiento = player.position - lastPlayerPosition;
        movimiento.y = 0;
        playerMoved = movimiento.magnitude > moveThreshold * Time.deltaTime;
        lastPlayerPosition = player.position;

        base.Update();
        if (animator != null) animator.SetFloat("Speed", IsDead ? 0 : agent.velocity.magnitude);
    }

    // Deja lista la cápsula al agregar el script en el editor
    void Reset()
    {
        eyeHeight = 0.6f;
        patrolSpeed = 2f;
        visionDistance = 18f;
        visionAngle = 60f;
        attackDistance = 2f;

        NavMeshAgent capsula = GetComponent<NavMeshAgent>();
        if (capsula == null) return;
        capsula.baseOffset = 1f;        // el pivote de la cápsula está en el centro
        capsula.height = 2f;
        capsula.radius = 0.5f;
        capsula.angularSpeed = 240f;
        capsula.acceleration = 12f;
    }
}
