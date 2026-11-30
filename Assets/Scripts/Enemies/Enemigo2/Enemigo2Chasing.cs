using UnityEngine;
using UnityEngine.AI;

// Persigue al jugador mientras no lo esté mirando.
public class Enemigo2Chasing : State
{
    Enemigo2Controller enemigo;
    float lostTimer = 0;

    public Enemigo2Chasing(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.CHASING;
        enemigo = npc.GetComponent<Enemigo2Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetBool("IsChasing", true);
        agent.speed = enemigo.chaseSpeed;
        agent.isStopped = false;
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.SetBool("IsChasing", false);
        base.Exit();
    }
    public override void Update()
    {
        enemigo.chaseTimer += Time.deltaTime;

        // Aunque te pierda de vista te sigue unos segundos (memoryTime)
        if (isPlayerClose(enemigo.loseDistance) && hasLineOfSight()) lostTimer = 0;
        else lostTimer += Time.deltaTime;

        if (isPlayerLookingAtMe())
        {
            nextState = new Enemigo2Frozen(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (canAttackPlayer())
        {
            nextState = new Enemigo2Attack(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (playerInfo.IsDead || lostTimer >= enemigo.memoryTime)
        {
            enemigo.chaseTimer = 0;
            nextState = new Enemigo2Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (enemigo.chaseTimer >= enemigo.chaseTime)
        {
            nextState = new Enemigo2Resting(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else
        {
            agent.SetDestination(player.position);
        }
    }
}
