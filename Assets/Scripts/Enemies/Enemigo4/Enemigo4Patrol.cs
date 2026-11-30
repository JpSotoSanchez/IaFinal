using UnityEngine;
using UnityEngine.AI;

// Patrulla y cada cierto tiempo se detiene a escanear.
public class Enemigo4Patrol : Patrol
{
    Enemigo4Controller enemigo;
    float timer = 0;

    public Enemigo4Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        enemigo = npc.GetComponent<Enemigo4Controller>();
    }

    public override void Update()
    {
        base.Update();
        timer += Time.deltaTime;
        if (timer >= enemigo.scanInterval)
        {
            nextState = new Enemigo4Scanning(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
