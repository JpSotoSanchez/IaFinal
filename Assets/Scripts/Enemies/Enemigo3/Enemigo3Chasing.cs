using UnityEngine;
using UnityEngine.AI;

// Ruge y corre hacia el último ruido (no hacia el jugador). Cerca del ruido acelera.
public class Enemigo3Chasing : State
{
    Enemigo3Controller enemigo;
    float timer = 0;
    bool roaring = false;

    public Enemigo3Chasing(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.CHASING;
        enemigo = npc.GetComponent<Enemigo3Controller>();
    }

    public override void Enter()
    {
        roaring = enemigo.Roar();
        if (animator != null)
        {
            animator.SetBool("IsChasing", true);
            if (roaring) animator.SetTrigger("isRoaring");
        }
        agent.isStopped = roaring;
        if (roaring) agent.velocity = Vector3.zero;
        agent.speed = enemigo.chaseSpeed;
        GoToNoise();
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null)
        {
            animator.ResetTrigger("isRoaring");
            animator.SetBool("IsChasing", false);
        }
        base.Exit();
    }
    public override void Update()
    {
        if (enemigo.heardNoise) GoToNoise();

        // Se queda quieto mientras ruge
        timer += Time.deltaTime;
        if (roaring && timer < enemigo.roarTime) return;
        agent.isStopped = false;

        float distancia = Vector3.Distance(npc.transform.position, enemigo.noisePosition);
        agent.speed = distancia < enemigo.lungeDistance ? enemigo.lungeSpeed : enemigo.chaseSpeed;

        if (hasArrived())
        {
            nextState = new Enemigo3Attack(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    void GoToNoise()
    {
        enemigo.heardNoise = false;
        agent.SetDestination(enemigo.noisePosition);
    }
}
