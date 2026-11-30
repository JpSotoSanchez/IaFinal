using UnityEngine;
using UnityEngine.AI;

// Embiste sin frenar, golpea una vez, espera un momento y vuelve a perseguir desde la velocidad inicial.
public class Enemigo5Attack : State
{
    Enemigo5Controller enemigo;
    float timer = 0;
    bool yaAtaco = false;

    public Enemigo5Attack(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ATTACK;
        enemigo = npc.GetComponent<Enemigo5Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isAttacking");
        // No frena hasta dar el golpe: conserva la velocidad que traía en Chasing
        agent.autoBraking = false;
        agent.SetDestination(player.position);
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isAttacking");
        agent.autoBraking = true;
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;
        canSeePlayer();   // actualiza lastKnownPosition

        if (!yaAtaco)
        {
            agent.SetDestination(player.position);
            if (timer < enemigo.attackDelay) return;

            yaAtaco = true;
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            if (canAttackPlayer()) playerInfo.TakeDamage(enemigo.damage);
        }
        else if (timer >= enemigo.attackDelay + enemigo.attackCooldown)
        {
            nextState = new Enemigo5Chasing(npc, agent, animator, player, false);
            stage = EVENT.EXIT;
        }
    }
}
