using UnityEngine;
using UnityEngine.AI;

// Recarga la escopeta. Es el momento para escapar.
public class Enemigo4Reloading : State
{
    Enemigo4Controller enemigo;
    float timer = 0;

    public Enemigo4Reloading(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.RELOADING;
        enemigo = npc.GetComponent<Enemigo4Controller>();
    }

    public override void Enter()
    {
        // animator.SetTrigger("isReloading");
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isReloading");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;
        if (canSeePlayer()) LookAtPlayer(enemigo.aimTurnSpeed);   // recuerda dónde lo vio

        if (canAttackPlayer())
        {
            // Si lo interrumpen tiene que empezar a recargar otra vez
            nextState = new Enemigo4Attack(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (timer >= enemigo.reloadTime)
        {
            enemigo.ammo = enemigo.maxAmmo;
            nextState = new Enemigo4Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
