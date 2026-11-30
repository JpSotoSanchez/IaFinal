using UnityEngine;
using UnityEngine.AI;

// Patrulla que usan todos. Cada enemigo hereda de aquí y agrega cuándo deja de patrullar.
public class Patrol : State
{
    public Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.PATROL;
    }

    public override void Enter()
    {
        // animator.SetTrigger("isWalking");
        agent.speed = enemy.patrolSpeed;
        agent.isStopped = false;
        enemy.alerted = false;   // olvida rugidos viejos
        GoToCheckpoint();
        base.Enter();
    }
    public override void Exit()
    {
        // animator.ResetTrigger("isWalking");
        base.Exit();
    }
    public override void Update()
    {
        if (enemy.alerted)
        {
            enemy.alerted = false;
            agent.SetDestination(enemy.lastKnownPosition);
        }
        else if (hasArrived())
        {
            if (enemy.checkpoints.Length > 0)
                enemy.currentCheckpointIndex = (enemy.currentCheckpointIndex + 1) % enemy.checkpoints.Length;
            GoToCheckpoint();
        }
    }

    void GoToCheckpoint()
    {
        if (enemy.checkpoints.Length > 0)
        {
            agent.SetDestination(enemy.checkpoints[enemy.currentCheckpointIndex].position);
            return;
        }

        // Sin checkpoints: un punto aleatorio del NavMesh
        Vector2 random = Random.insideUnitCircle * enemy.patrolRadius;
        Vector3 punto = npc.transform.position + new Vector3(random.x, 0, random.y);
        if (NavMesh.SamplePosition(punto, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }
}
