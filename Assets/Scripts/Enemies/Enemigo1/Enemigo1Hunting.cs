using UnityEngine;
using UnityEngine.AI;

// Sigue al jugador buscando llegar por detrás.
public class Enemigo1Hunting : State
{
    Enemigo1Controller enemigo;

    public Enemigo1Hunting(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.HUNTING;
        enemigo = npc.GetComponent<Enemigo1Controller>();
    }

    public override void Enter()
    {
        // La animación de caminar se activa sola con Speed
        agent.speed = enemigo.huntSpeed;
        agent.isStopped = false;
        base.Enter();
    }
    public override void Update()
    {
        bool meMira = isPlayerLookingAtMe();

        if (enemigo.UpdateAnger(meMira && isPlayerClose(enemigo.angerDistance)))
        {
            nextState = new Enemigo1Enraged(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (meMira)
        {
            nextState = new Enemigo1Retreating(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (canAttackPlayer())
        {
            nextState = new Enemigo1Attack(npc, agent, animator, player, false);
            stage = EVENT.EXIT;
        }
        else if (!isPlayerClose(enemigo.loseDistance))
        {
            nextState = new Enemigo1Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else
        {
            agent.SetDestination(GetStalkPoint());
        }
    }

    // Si ya está detrás va directo al jugador. Si no, primero lo rodea por el lado más cercano.
    Vector3 GetStalkPoint()
    {
        Vector3 haciaEnemigo = npc.transform.position - player.position;
        haciaEnemigo.y = 0;

        // Dot: 1 = está enfrente del jugador, -1 = está justo detrás
        if (Vector3.Dot(player.forward, haciaEnemigo.normalized) < -0.3f)
            return player.position;

        float lado = Vector3.Dot(player.right, haciaEnemigo) >= 0 ? 1 : -1;
        Vector3 direccion = (player.right * lado - player.forward).normalized;
        Vector3 punto = player.position + direccion * enemigo.flankDistance;

        if (NavMesh.SamplePosition(punto, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            return hit.position;
        return player.position;
    }
}
