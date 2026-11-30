using UnityEngine;
using UnityEngine.AI;

// Espera un momento y mata al jugador.
// Si ataca por sorpresa (no furioso) y el jugador voltea a verlo, cancela y se aleja.
public class Enemigo1Attack : State
{
    Enemigo1Controller enemigo;
    float timer = 0;
    bool furioso;

    public Enemigo1Attack(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player, bool _furioso)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ATTACK;
        furioso = _furioso;
        enemigo = npc.GetComponent<Enemigo1Controller>();
    }

    public override void Enter()
    {
        // animator.SetTrigger("isAttacking");   // el modelo todavía no tiene animación de ataque
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isAttacking");
        base.Exit();
    }
    public override void Update()
    {
        if (!furioso && isPlayerLookingAtMe())
        {
            nextState = new Enemigo1Retreating(npc, agent, animator, player);
            stage = EVENT.EXIT;
            return;
        }

        LookAtPlayer(10f);
        timer += Time.deltaTime;
        if (timer < enemigo.attackDelay) return;

        if (canAttackPlayer())
        {
            playerInfo.Kill();
            nextState = new Enemigo1Patrol(npc, agent, animator, player);
        }
        else if (furioso)
        {
            nextState = new Enemigo1Enraged(npc, agent, animator, player);
        }
        else
        {
            nextState = new Enemigo1Hunting(npc, agent, animator, player);
        }
        stage = EVENT.EXIT;
    }
}
