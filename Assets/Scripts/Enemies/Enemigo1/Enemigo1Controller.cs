using UnityEngine;

// Enemigo 1: depredador sigiloso. Te sigue por detrás, se aleja si lo miras
// y se enfurece si lo miras demasiado tiempo.
public class Enemigo1Controller : EnemyController
{
    [Header("Hunting")]
    public float detectDistance = 25f;
    public float loseDistance = 35f;
    public float huntSpeed = 3f;
    public float flankDistance = 5f;    // qué tan lejos te rodea para llegar por atrás

    [Header("Retreating")]
    public float retreatSpeed = 5f;
    public float retreatDistance = 8f;
    public float retreatTime = 3f;

    [Header("Enraged")]
    public float angerLimit = 4f;       // segundos que aguanta que lo mires de cerca
    public float angerDistance = 12f;   // más lejos que esto, mirarlo no lo enoja
    public float angerCooldown = 0.5f;  // cuánto se calma por segundo si no lo miras
    public float enragedSpeed = 7f;
    public float enragedTime = 10f;
    public float howlTime = 1.5f;       // tiempo quieto mientras aúlla

    [Header("Attack")]
    public float attackDelay = 0.4f;

    [Header("Debug Enemigo 1")]
    public float anger = 0;

    public override State GetInitialState()
    {
        return new Enemigo1Patrol(this.gameObject, agent, animator, player);
    }

    protected override void Update()
    {
        base.Update();
        // Con Speed el Animator cambia solo entre Idle y Patrol
        if (animator != null) animator.SetFloat("Speed", IsDead ? 0 : agent.velocity.magnitude);
    }

    // Temporizador de agresividad. Regresa true cuando ya se enfureció.
    public bool UpdateAnger(bool loEstanMirando)
    {
        if (loEstanMirando) anger += Time.deltaTime;
        else anger -= angerCooldown * Time.deltaTime;
        anger = Mathf.Clamp(anger, 0, angerLimit);
        return anger >= angerLimit;
    }
}
