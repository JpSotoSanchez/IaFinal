using UnityEngine;
using UnityEngine.AI;

public class Enemigo1Patrol : Patrol
{
    Enemigo1Controller enemigo;

    public Enemigo1Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        enemigo = npc.GetComponent<Enemigo1Controller>();
    }

    public override void Update()
    {
        base.Update();
        // Detecta por posición, no necesita verte
        if (isPlayerClose(enemigo.detectDistance))
        {
            nextState = new Enemigo1Hunting(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
