using UnityEngine;
using UnityEngine.AI;

// Va a la última posición donde vio al jugador y lo busca ahí.
public class Enemigo5Investigating : State
{
    Enemigo5Controller enemigo;
    float timer = 0;

    public Enemigo5Investigating(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.INVESTIGATING;
        enemigo = npc.GetComponent<Enemigo5Controller>();
    }

    public override void Enter()
    {
        // animator.SetTrigger("isWalking");
        agent.speed = enemigo.investigateSpeed;
        agent.isStopped = false;
        agent.SetDestination(enemigo.lastKnownPosition);
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isWalking");
        base.Exit();
    }
    public override void Update()
    {
        if (canSeePlayer())
        {
            nextState = new Enemigo5Chasing(npc, agent, animator, player, false);
            stage = EVENT.EXIT;
        }
        else if (hasArrived())
        {
            npc.transform.Rotate(0, enemigo.searchTurnSpeed * Time.deltaTime, 0);
            timer += Time.deltaTime;
            if (timer >= enemigo.searchTime)
            {
                nextState = new Enemigo5Patrol(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }
    }
}
