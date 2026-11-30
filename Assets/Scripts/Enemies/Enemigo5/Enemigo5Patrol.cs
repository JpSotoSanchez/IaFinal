using UnityEngine;
using UnityEngine.AI;

// Patrulla hasta que ve al jugador. No reacciona a los ruidos.
public class Enemigo5Patrol : Patrol
{
    Enemigo5Controller enemigo;

    public Enemigo5Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        enemigo = npc.GetComponent<Enemigo5Controller>();
    }

    public override void Update()
    {
        base.Update();
        if (canSeePlayer())
        {
            nextState = new Enemigo5Chasing(npc, agent, animator, player, true);
            stage = EVENT.EXIT;
        }
    }
}
