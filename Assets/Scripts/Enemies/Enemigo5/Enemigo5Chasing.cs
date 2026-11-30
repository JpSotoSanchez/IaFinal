using UnityEngine;
using UnityEngine.AI;

// Persigue cada vez más rápido. Solo ruge cuando acaba de descubrir al jugador.
public class Enemigo5Chasing : State
{
    Enemigo5Controller enemigo;
    bool roaring;
    float timer = 0;
    float lostTimer = 0;
    float blockedTimer = 0;
    float topSpeed = 0;
    Vector3 lastPosition;

    public Enemigo5Chasing(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player, bool _roaring)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.CHASING;
        roaring = _roaring;
        enemigo = npc.GetComponent<Enemigo5Controller>();
    }

    public override void Enter()
    {
        if (animator != null)
        {
            animator.SetBool("IsChasing", true);
            if (roaring) animator.SetTrigger("isRoaring");
        }
        enemigo.currentSpeed = enemigo.startSpeed;
        lastPosition = npc.transform.position;

        // El NavMesh da la ruta, pero la velocidad y el giro los controla Run()
        agent.updateRotation = false;
        agent.autoBraking = false;
        agent.acceleration = 1f;
        agent.velocity = Vector3.zero;
        agent.isStopped = roaring;
        agent.SetDestination(enemigo.lastKnownPosition);
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null)
        {
            animator.ResetTrigger("isRoaring");
            animator.SetBool("IsChasing", false);
        }
        agent.updateRotation = true;
        agent.autoBraking = true;
        agent.acceleration = enemigo.normalAcceleration;
        enemigo.currentSpeed = 0;
        if (enemigo.logStates) Debug.Log($"{npc.name}: velocidad máxima en esta persecución {topSpeed:0.0}", npc);
        base.Exit();
    }
    public override void Update()
    {
        bool llego = hasArrived();    // antes de SetDestination, porque después la ruta queda pendiente
        bool loVe = canSeePlayer();   // también actualiza lastKnownPosition

        if (roaring)
        {
            LookAtPlayer(5f);
            timer += Time.deltaTime;
            if (timer < enemigo.roarTime) return;
            roaring = false;
            agent.isStopped = false;
        }

        if (loVe) lostTimer = 0;
        else lostTimer += Time.deltaTime;

        if (playerInfo.IsDead)
        {
            nextState = new Enemigo5Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (canAttackPlayer())
        {
            nextState = new Enemigo5Attack(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (lostTimer >= enemigo.loseTime || (!loVe && llego))
        {
            nextState = new Enemigo5Investigating(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (llego)
        {
            // Lo ve pero no hay camino para llegar más cerca
            enemigo.currentSpeed = enemigo.startSpeed;
            agent.velocity = Vector3.zero;
            LookAtPlayer(5f);
            agent.SetDestination(enemigo.lastKnownPosition);
        }
        else
        {
            agent.SetDestination(enemigo.lastKnownPosition);
            Run();
        }
        lastPosition = npc.transform.position;
    }

    // Solo avanza hacia donde está volteando. Entre más rápido va, más lento gira.
    void Run()
    {
        agent.speed = enemigo.currentSpeed;

        Vector3 direccion = agent.desiredVelocity;   // hacia dónde va la ruta del NavMesh
        direccion.y = 0;
        float angle = 0;
        if (direccion.magnitude > 0.1f)
        {
            angle = Vector3.Angle(npc.transform.forward, direccion);
            float porcentaje = Mathf.InverseLerp(enemigo.startSpeed, enemigo.maxSpeed, enemigo.currentSpeed);
            float giro = Mathf.Lerp(enemigo.slowTurnSpeed, enemigo.fastTurnSpeed, porcentaje);
            npc.transform.rotation = Quaternion.RotateTowards(npc.transform.rotation,
                Quaternion.LookRotation(direccion), giro * Time.deltaTime);
        }

        if (HitWall())
        {
            if (enemigo.logStates) Debug.Log($"{npc.name}: chocó a {enemigo.currentSpeed:0.0} m/s", npc);
            enemigo.currentSpeed = enemigo.startSpeed;
            blockedTimer = 0;
        }
        else if (angle > enemigo.brakeAngle)
        {
            enemigo.currentSpeed = Mathf.MoveTowards(enemigo.currentSpeed, enemigo.startSpeed,
                                                     enemigo.braking * Time.deltaTime);
        }
        else
        {
            enemigo.currentSpeed = Mathf.MoveTowards(enemigo.currentSpeed, enemigo.maxSpeed,
                                                     enemigo.speedUp * Time.deltaTime);
        }

        topSpeed = Mathf.Max(topSpeed, enemigo.currentSpeed);
        agent.velocity = npc.transform.forward * enemigo.currentSpeed;
    }

    // Chocó si va rápido pero casi no avanzó durante 0.1 segundos
    bool HitWall()
    {
        float avance = Vector3.Distance(npc.transform.position, lastPosition);
        bool vaRapido = enemigo.currentSpeed > enemigo.startSpeed + 1f;

        if (vaRapido && avance < enemigo.currentSpeed * Time.deltaTime * 0.4f)
            blockedTimer += Time.deltaTime;
        else
            blockedTimer = 0;
        return blockedTimer >= 0.1f;
    }
}
