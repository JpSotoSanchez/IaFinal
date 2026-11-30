using UnityEngine;
using UnityEngine.AI;

// Aúlla y persigue al jugador de frente, ya no le importa que lo miren.
public class Enemigo1Enraged : State
{
    Enemigo1Controller enemigo;
    float timer = 0;

    public Enemigo1Enraged(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ENRAGED;
        enemigo = npc.GetComponent<Enemigo1Controller>();
    }

    public override void Enter()
    {
        animator.SetTrigger("Howl");
        animator.SetBool("IsChasing", true);
        agent.speed = enemigo.enragedSpeed;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        animator.ResetTrigger("Howl");
        animator.SetBool("IsChasing", false);
        enemigo.anger = 0;
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;

        // Primero aúlla: es el aviso para que el jugador corra
        if (timer < enemigo.howlTime)
        {
            LookAtPlayer(5f);
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);

        if (canAttackPlayer())
        {
            nextState = new Enemigo1Attack(npc, agent, animator, player, true);
            stage = EVENT.EXIT;
        }
        else if (playerInfo.IsDead || timer >= enemigo.howlTime + enemigo.enragedTime)
        {
            nextState = new Enemigo1Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
