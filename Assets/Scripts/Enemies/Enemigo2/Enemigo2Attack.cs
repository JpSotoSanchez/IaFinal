using UnityEngine;
using UnityEngine.AI;

// Golpea una vez y descansa. Si volteas a verlo antes del golpe se congela.
public class Enemigo2Attack : State
{
    Enemigo2Controller enemigo;
    float timer = 0;

    public Enemigo2Attack(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ATTACK;
        enemigo = npc.GetComponent<Enemigo2Controller>();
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
        if (isPlayerLookingAtMe())
        {
            nextState = new Enemigo2Frozen(npc, agent, animator, player);
            stage = EVENT.EXIT;
            return;
        }

        LookAtPlayer(10f);
        timer += Time.deltaTime;
        if (timer < enemigo.attackDelay) return;

        if (canAttackPlayer())
        {
            playerInfo.TakeDamage(enemigo.damage);
            nextState = new Enemigo2Resting(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else
        {
            nextState = new Enemigo2Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
