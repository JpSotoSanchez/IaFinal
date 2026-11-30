using UnityEngine;
using UnityEngine.AI;

// Se cansó o acaba de atacar: descansa antes de volver a perseguir.
public class Enemigo2Resting : State
{
    Enemigo2Controller enemigo;
    float timer = 0;

    public Enemigo2Resting(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.RESTING;
        enemigo = npc.GetComponent<Enemigo2Controller>();
    }

    public override void Enter()
    {
        // animator.SetTrigger("isIdle");
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        enemigo.chaseTimer = 0;
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isIdle");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;
        if (timer < enemigo.restTime) return;

        if (isPlayerClose(enemigo.loseDistance))
        {
            nextState = new Enemigo2Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else
        {
            nextState = new Enemigo2Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
