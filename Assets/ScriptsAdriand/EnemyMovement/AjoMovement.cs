using UnityEngine;

// El ajo persigue igual que la base, pero más lento.
public class AjoMovement : EnemyChase
{
    // Velocidad por defecto al añadir el componente.
    void Reset() => speed = 1.2f;
}
