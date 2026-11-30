using UnityEngine;
using UnityEngine.AI;

// Va a donde escuchó el ruido y se queda escuchando.
public class Enemigo3Suspicious : State
{
    Enemigo3Controller enemigo;
    float timer = 0;

    public Enemigo3Suspicious(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.SUSPICIOUS;
        enemigo = npc.GetComponent<Enemigo3Controller>();
    }

    public override void Enter()
    {
        // animator.SetTrigger("isWalking");
        agent.speed = enemigo.suspiciousSpeed;
        agent.isStopped = false;
        GoToNoise();
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isWalking");
        base.Exit();
    }
    public override void Update()
    {
        if (enemigo.heardNoise && enemigo.noiseLevel >= enemigo.noiseLimit)
        {
            nextState = new Enemigo3Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (enemigo.heardNoise)
        {
            timer = 0;
            GoToNoise();
        }
        else if (hasArrived())
        {
            timer += Time.deltaTime;
            if (timer >= enemigo.listenTime)
            {
                nextState = new Enemigo3Patrol(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }
    }

    void GoToNoise()
    {
        enemigo.heardNoise = false;
        agent.SetDestination(enemigo.noisePosition);
    }
}
