using UnityEngine;
using UnityEngine.AI;

// Patrulla lento hasta que escucha algo.
public class Enemigo3Patrol : Patrol
{
    Enemigo3Controller enemigo;

    public Enemigo3Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        enemigo = npc.GetComponent<Enemigo3Controller>();
    }

    public override void Update()
    {
        base.Update();
        if (enemigo.heardNoise)
        {
            nextState = new Enemigo3Suspicious(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
