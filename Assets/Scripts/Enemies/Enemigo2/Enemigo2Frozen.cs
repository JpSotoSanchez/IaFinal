using UnityEngine;
using UnityEngine.AI;

// El jugador lo está mirando: no se mueve ni gira.
public class Enemigo2Frozen : State
{
    Enemigo2Controller enemigo;

    public Enemigo2Frozen(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.FROZEN;
        enemigo = npc.GetComponent<Enemigo2Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.speed = 0;   // congela la animación en la pose en la que iba
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        agent.updateRotation = false;
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.speed = 1;
        agent.updateRotation = true;
        base.Exit();
    }
    public override void Update()
    {
        agent.velocity = Vector3.zero;   // regla fundamental: si lo miran, velocidad cero

        if (playerInfo.IsDead)
        {
            enemigo.chaseTimer = 0;
            nextState = new Enemigo2Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (!isPlayerLookingAtMe())
        {
            nextState = new Enemigo2Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
