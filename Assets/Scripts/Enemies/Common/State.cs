using UnityEngine;
using UnityEngine.AI;

// Clase base de todos los estados. Aquí van los sensores que comparten los enemigos.
public class State
{
    // Cuando hagamos otro enemigo agregamos aquí sus estados
    public enum STATE
    {
        PATROL, STUNNED,                        // los usan todos
        HUNTING, RETREATING, ENRAGED, ATTACK,   // Enemigo 1 (ATTACK lo usan varios)
        CHASING, FROZEN, RESTING,               // Enemigo 2 (CHASING lo usan varios)
        SUSPICIOUS,                             // Enemigo 3
        SCANNING, SHOOTING, RELOADING,          // Enemigo 4
        INVESTIGATING                           // Enemigo 5
    };
    public enum EVENT
    {
        ENTER, UPDATE, EXIT
    };
    public STATE name;
    protected EVENT stage;
    protected GameObject npc;
    protected NavMeshAgent agent;
    protected Animator animator;        // es null en las cápsulas
    protected Transform player;
    protected State nextState;
    protected EnemyController enemy;    // valores del Inspector
    protected IPlayer playerInfo;       // ojos, muerte y daño del jugador

    public State(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
    {
        npc = _npc;
        agent = _agent;
        animator = _animator;
        player = _player;
        enemy = npc.GetComponent<EnemyController>();
        playerInfo = player.GetComponent<IPlayer>();
        stage = EVENT.ENTER;
    }

    public virtual void Enter() { stage = EVENT.UPDATE; }
    public virtual void Update() { stage = EVENT.UPDATE; }
    public virtual void Exit() { stage = EVENT.EXIT; }

    public State Process()
    {
        if (stage == EVENT.ENTER) Enter();
        if (stage == EVENT.UPDATE) Update();
        if (stage == EVENT.EXIT)
        {
            Exit();
            return nextState;
        }
        return this;
    }

    // ---------- Sensores ----------

    // Distancia + ángulo + que no haya pared. Guarda la última posición donde lo vio.
    public bool canSeePlayer()
    {
        if (playerInfo.IsDead) return false;

        Vector3 direccion = player.position - npc.transform.position;
        direccion.y = 0;
        float angle = Vector3.Angle(npc.transform.forward, direccion);

        if (direccion.magnitude < enemy.visionDistance && angle <= enemy.visionAngle && hasLineOfSight())
        {
            enemy.lastKnownPosition = player.position;
            return true;
        }
        return false;
    }

    public bool canAttackPlayer()
    {
        return isPlayerClose(enemy.attackDistance) && hasLineOfSight();
    }

    public bool isPlayerClose(float distancia)
    {
        Vector3 direccion = player.position - npc.transform.position;
        return !playerInfo.IsDead && direccion.magnitude < distancia;
    }

    // ¿El jugador está viendo a este enemigo? Basta con que vea su cabeza o su cuerpo.
    public bool isPlayerLookingAtMe()
    {
        enemy.playerIsLooking = !playerInfo.IsDead
            && (playerSeesPoint(enemy.EyePosition) || playerSeesPoint(enemy.BodyPosition));
        return enemy.playerIsLooking;
    }

    bool playerSeesPoint(Vector3 punto)
    {
        Vector3 direccion = punto - playerInfo.Eyes.position;
        float angle = Vector3.Angle(playerInfo.Eyes.forward, direccion);
        return direccion.magnitude < enemy.playerLookDistance
            && angle <= enemy.playerLookAngle
            && hasLineOfSight(punto);
    }

    // Rayo de los ojos del enemigo a los del jugador. Ignora los colliders de ellos dos,
    // si toca cualquier otra cosa es que hay algo tapando.
    public bool hasLineOfSight()
    {
        return hasLineOfSight(enemy.EyePosition);
    }

    bool hasLineOfSight(Vector3 origen)
    {
        Vector3 direccion = playerInfo.Eyes.position - origen;
        RaycastHit[] hits = Physics.RaycastAll(origen, direccion.normalized, direccion.magnitude,
                                               enemy.visionMask, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            bool esEnemigo = hit.transform.IsChildOf(npc.transform);
            bool esJugador = hit.transform.IsChildOf(player);
            if (!esEnemigo && !esJugador) return false;
        }
        return true;
    }

    // ---------- Movimiento ----------

    protected void LookAtPlayer(float rotationSpeed)
    {
        Vector3 direccion = player.position - npc.transform.position;
        direccion.y = 0;
        if (direccion == Vector3.zero) return;
        npc.transform.rotation = Quaternion.Slerp(npc.transform.rotation,
            Quaternion.LookRotation(direccion), Time.deltaTime * rotationSpeed);
    }

    protected bool hasArrived()
    {
        return !agent.pathPending && agent.remainingDistance < 1;
    }
}
