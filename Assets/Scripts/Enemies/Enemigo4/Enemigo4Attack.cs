using UnityEngine;
using UnityEngine.AI;

// El jugador se acercó demasiado: lo golpea.
public class Enemigo4Attack : State
{
    Enemigo4Controller enemigo;
    float timer = 0;
    bool yaAtaco = false;

    public Enemigo4Attack(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ATTACK;
        enemigo = npc.GetComponent<Enemigo4Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isAttacking");
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isAttacking");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;
        canSeePlayer();   // actualiza lastKnownPosition

        if (!yaAtaco)
        {
            LookAtPlayer(10f);
            if (timer < enemigo.attackDelay) return;

            yaAtaco = true;
            if (canAttackPlayer()) playerInfo.TakeDamage(enemigo.meleeDamage);
        }
        else if (timer >= enemigo.attackDelay + enemigo.attackCooldown)
        {
            nextState = new Enemigo4Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
