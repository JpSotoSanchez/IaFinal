using UnityEngine;
using UnityEngine.AI;

// Apunta, dispara y espera un momento. Si lo pierde de vista al apuntar, lo persigue.
public class Enemigo4Shooting : State
{
    Enemigo4Controller enemigo;
    float timer = 0;
    bool yaDisparo = false;

    public Enemigo4Shooting(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player)
        : base(_npc, _agent, _animator, _player)
    {
        name = STATE.SHOOTING;
        enemigo = npc.GetComponent<Enemigo4Controller>();
    }

    public override void Enter()
    {
        if (animator != null) animator.SetTrigger("Special");
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        base.Enter();
    }
    public override void Exit()
    {
        if (animator != null) animator.ResetTrigger("Special");
        base.Exit();
    }
    public override void Update()
    {
        timer += Time.deltaTime;

        if (!yaDisparo)
        {
            if (canAttackPlayer())
            {
                nextState = new Enemigo4Attack(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }
            if (!canSeePlayer())
            {
                nextState = new Enemigo4Chasing(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }

            LookAtPlayer(enemigo.aimTurnSpeed);
            if (timer < enemigo.aimTime) return;

            yaDisparo = true;
            timer = 0;
            Shoot();
        }
        else if (timer >= enemigo.shootCooldown)
        {
            // Chasing decide si vuelve a disparar, recarga o lo sigue
            nextState = new Enemigo4Chasing(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    // Escopeta: cada perdigón es un raycast con una desviación aleatoria
    void Shoot()
    {
        enemigo.ammo--;

        // Dispara hacia donde está volteando, solo ajusta la altura.
        // Como gira poco a poco, moverte rápido hacia un lado ayuda a esquivar.
        Vector3 origen = enemy.EyePosition;
        Vector3 objetivo = player.position + Vector3.up * 0.9f;   // centro del jugador
        Vector3 horizontal = objetivo - origen;
        horizontal.y = 0;
        Vector3 direccion = npc.transform.forward * horizontal.magnitude + Vector3.up * (objetivo.y - origen.y);
        Quaternion apuntar = Quaternion.LookRotation(direccion);

        int impactos = 0;
        for (int i = 0; i < enemigo.pellets; i++)
        {
            Vector2 desviacion = Random.insideUnitCircle * enemigo.spreadAngle;
            Vector3 perdigon = apuntar * Quaternion.Euler(desviacion.x, desviacion.y, 0) * Vector3.forward;
            Debug.DrawRay(origen, perdigon * enemigo.shootRange, Color.red, 1f);
            if (HitsPlayer(origen, perdigon)) impactos++;
        }

        Debug.Log($"{npc.name}: disparo, {impactos}/{enemigo.pellets} perdigones, balas {enemigo.ammo}", npc);
        if (impactos > 0) playerInfo.TakeDamage(impactos * enemigo.pelletDamage);
    }

    // ¿Lo primero que toca el perdigón (sin contar al enemigo) es el jugador?
    bool HitsPlayer(Vector3 origen, Vector3 direccion)
    {
        RaycastHit[] hits = Physics.RaycastAll(origen, direccion, enemigo.shootRange,
                                               enemy.visionMask, QueryTriggerInteraction.Ignore);
        float distanciaMinima = Mathf.Infinity;
        bool esJugador = false;
        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(npc.transform) || hit.distance >= distanciaMinima) continue;
            distanciaMinima = hit.distance;
            esJugador = hit.transform.IsChildOf(player);
        }
        return esJugador;
    }
}
