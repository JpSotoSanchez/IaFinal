using UnityEngine;
using UnityEngine.AI;

// Da una vuelta completa buscando movimiento. Si el jugador está quieto no lo descubre.
public class Enemigo4Scanning : State
{
    Enemigo4Controller enemigo;
    float timer = 0;

    public Enemigo4Scanning(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.SCANNING;
        enemigo = npc.GetComponent<Enemigo4Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isScanning");
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isScanning");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;
        npc.transform.Rotate(0, 360f / enemigo.scanTime * Time.deltaTime, 0);

        if (enemigo.playerMoved && canSeePlayer())
        {
            nextState = new Enemigo4Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (timer >= enemigo.scanTime)
        {
            nextState = new Enemigo4Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
