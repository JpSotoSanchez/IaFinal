using UnityEngine;

// Lo que los enemigos necesitan saber del jugador (lo implementa PlayerCharacter).
public interface IPlayer
{
    Transform Eyes { get; }          // cámara del jugador
    bool IsMoving { get; }           // se está desplazando
    bool IsLookingAround { get; }    // está moviendo la cámara
    bool IsDead { get; }

    bool IsLookingAt(Transform target, float maxAngle);

    void TakeDamage(int amount);
    void Kill();
}
