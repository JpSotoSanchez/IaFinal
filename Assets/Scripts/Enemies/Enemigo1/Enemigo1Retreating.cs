using UnityEngine;
using UnityEngine.AI;

// El jugador lo miró: se aleja. Si lo siguen mirando se enfurece.
public class Enemigo1Retreating : State
{
    Enemigo1Controller enemigo;
    float timer = 0;

    public Enemigo1Retreating(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.RETREATING;
        enemigo = npc.GetComponent<Enemigo1Controller>();
    }

    public override void Enter()
    {
        agent.speed = enemigo.retreatSpeed;
        agent.isStopped = false;
        agent.SetDestination(GetRetreatPoint());
        base.Enter();
    }
    public override void Update()
    {
        bool meMira = isPlayerLookingAtMe();

        // El tiempo para volver a acechar solo avanza si no lo miran
        if (meMira) timer = 0;
        else timer += Time.deltaTime;

        if (enemigo.UpdateAnger(meMira && isPlayerClose(enemigo.angerDistance)))
        {
            nextState = new Enemigo1Enraged(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (timer >= enemigo.retreatTime)
        {
            nextState = new Enemigo1Hunting(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (hasArrived())
        {
            // Si está acorralado se queda mirando al jugador
            LookAtPlayer(5f);
            if (meMira) agent.SetDestination(GetRetreatPoint());
        }
    }

    // Prueba varias direcciones y escoge el punto del NavMesh más lejano al jugador.
    Vector3 GetRetreatPoint()
    {
        Vector3 alejarse = npc.transform.position - player.position;
        alejarse.y = 0;
        alejarse.Normalize();

        Vector3 mejorPunto = npc.transform.position;
        float mejorDistancia = Vector3.Distance(mejorPunto, player.position);

        for (int angulo = -90; angulo <= 90; angulo += 45)
        {
            Vector3 direccion = Quaternion.Euler(0, angulo, 0) * alejarse;
            Vector3 punto = npc.transform.position + direccion * enemigo.retreatDistance;
            if (NavMesh.SamplePosition(punto, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                float distancia = Vector3.Distance(hit.position, player.position);
                if (distancia > mejorDistancia)
                {
                    mejorDistancia = distancia;
                    mejorPunto = hit.position;
                }
            }
        }
        return mejorPunto;
    }
}
