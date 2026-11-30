using UnityEngine;
using UnityEngine.AI;

// Se queda quieto un tiempo y regresa a su estado inicial.
public class Stunned : State
{
    float duration;
    float timer = 0;

    public Stunned(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player, float _duration)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.STUNNED;
        duration = _duration;
    }

    public override void Enter()
    {
        // animator.SetTrigger("isStunned");
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isStunned");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;
        if (timer >= duration)
        {
            nextState = enemy.GetInitialState();
            stage = EVENT.EXIT;
        }
    }
}
