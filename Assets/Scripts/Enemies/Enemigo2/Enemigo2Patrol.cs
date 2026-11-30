using UnityEngine;
using UnityEngine.AI;

// Camina lento. Si lo miras se congela y si te ve te persigue.
public class Enemigo2Patrol : Patrol
{
    Enemigo2Controller enemigo;

    public Enemigo2Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        enemigo = npc.GetComponent<Enemigo2Controller>();
    }

    public override void Update()
    {
        if (isPlayerLookingAtMe())
        {
            nextState = new Enemigo2Frozen(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (canSeePlayer())
        {
            nextState = new Enemigo2Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else
        {
            base.Update();
        }
    }
}
