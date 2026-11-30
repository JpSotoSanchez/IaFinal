using UnityEngine;
using UnityEngine.AI;

// Ataca donde escuchó el ruido. Si el jugador ya se fue en silencio, falla.
public class Enemigo3Attack : State
{
    Enemigo3Controller enemigo;
    float timer = 0;
    bool yaAtaco = false;

    public Enemigo3Attack(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.ATTACK;
        enemigo = npc.GetComponent<Enemigo3Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("isAttacking");
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("isAttacking");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;

        if (!yaAtaco)
        {
            // Antes del golpe todavía puede corregir si escucha otro ruido
            if (enemigo.heardNoise) GoToNoise();
            if (timer < enemigo.attackDelay) return;

            yaAtaco = true;
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            if (canAttackPlayer()) playerInfo.TakeDamage(enemigo.damage);
        }
        else if (timer >= enemigo.attackDelay + enemigo.attackCooldown)
        {
            // Solo sigue persiguiendo si escuchó algo después del golpe
            if (enemigo.heardNoise)
                nextState = new Enemigo3Chasing(npc, agent, animator, player);
            else
                nextState = new Enemigo3Suspicious(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    void GoToNoise()
    {
        enemigo.heardNoise = false;
        agent.SetDestination(enemigo.noisePosition);
    }
}
