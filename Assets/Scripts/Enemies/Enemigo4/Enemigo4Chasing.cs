using UnityEngine;
using UnityEngine.AI;

// Ya descubrió al jugador: va a la última posición donde lo vio y lo busca ahí.
public class Enemigo4Chasing : State
{
    Enemigo4Controller enemigo;
    float lostTimer = 0;

    public Enemigo4Chasing(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.CHASING;
        enemigo = npc.GetComponent<Enemigo4Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetBool("IsChasing", true);
        agent.speed = enemigo.chaseSpeed;
        agent.isStopped = false;
        agent.SetDestination(enemigo.lastKnownPosition);
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.SetBool("IsChasing", false);
        base.Exit();
    }
    public override void Update()
    {
        bool loVe = canSeePlayer();   // también actualiza lastKnownPosition
        if (loVe) lostTimer = 0;
        else lostTimer += Time.deltaTime;

        if (playerInfo.IsDead || lostTimer >= enemigo.aggressiveTime)
        {
            nextState = new Enemigo4Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (canAttackPlayer())
        {
            nextState = new Enemigo4Attack(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (enemigo.ammo <= 0)
        {
            nextState = new Enemigo4Reloading(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (loVe && isPlayerClose(enemigo.shootDistance))
        {
            nextState = new Enemigo4Shooting(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (loVe)
        {
            agent.SetDestination(enemigo.lastKnownPosition);
        }
        else if (hasArrived())
        {
            // Llegó y no está: gira para buscarlo
            npc.transform.Rotate(0, enemigo.searchTurnSpeed * Time.deltaTime, 0);
        }
    }
}
